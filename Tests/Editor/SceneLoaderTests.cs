using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using ITKamianets.Engine.Scene.Model;
using NUnit.Framework;
using UnityEngine;

namespace ITKamianets.Engine.Scene.Editor.Tests
{
    public class SceneLoaderTests
    {
        readonly List<GameObject> _made = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var go in _made)
            {
                if (go != null) Object.DestroyImmediate(go);
            }
            _made.Clear();
        }

        LoadedScene Load(SceneData data)
        {
            var loaded = SceneLoader.Load(data, null, new SceneLoadOptions { BuildSurfaces = false, BuildColliders = false });
            _made.Add(loaded.gameObject);
            return loaded;
        }

        static SceneObjectData Obj(string id, float x, string parent = null) => new SceneObjectData
        {
            Id = id,
            ParentId = parent,
            Transform = new TransformData { Position = new Vector3Data(x, 0f, 0f), Rotation = QuaternionData.Identity },
        };

        [Test]
        public void Repeated_and_missing_ids_become_unique_and_are_still_placed()
        {
            var data = SceneData.CreateEmpty("ids");
            data.Objects.Add(Obj("a", 1f));
            data.Objects.Add(Obj("a", 2f));
            data.Objects.Add(Obj(null, 3f));
            data.Objects.Add(Obj("a~2", 4f));

            var loaded = Load(data);
            var objects = loaded.Objects;
            Assert.AreEqual(4, objects.Length);

            var ids = new HashSet<string>();
            foreach (var o in objects) Assert.IsTrue(ids.Add(o.Id), "ids are unique: " + o.Id);

            // Every object got its transform, not only the first holder of an id.
            var xs = new HashSet<float>();
            foreach (var o in objects) xs.Add(o.transform.localPosition.x);
            CollectionAssert.AreEquivalent(new[] { 1f, 2f, 3f, 4f }, xs);
            Assert.AreEqual(1f, loaded.FindById("a").transform.localPosition.x, "the first holder keeps the id");
        }

        [Test]
        public void Ids_are_assigned_without_clashing()
        {
            var objects = new List<SceneObjectData> { Obj("a", 0), Obj("a", 0), Obj("a~2", 0), Obj("", 0), Obj("object-1", 0) };
            var ids = SceneIds.Assign(objects, out var renamed);
            CollectionAssert.AreEqual(new[] { "a", "a~3", "a~2", "object-2", "object-1" }, ids);
            Assert.AreEqual(2, renamed.Count);
        }

        [Test]
        public void A_missing_rotation_is_no_rotation()
        {
            var data = SceneData.CreateEmpty("rot");
            data.Objects.Add(new SceneObjectData { Id = "r", Transform = new TransformData { Position = Vector3Data.Zero } });
            var loaded = Load(data);
            Assert.AreEqual(Quaternion.identity, loaded.FindById("r").transform.localRotation);
        }

        [Test]
        public void Transforms_are_saved_relative_to_the_parent_object()
        {
            var data = SceneData.CreateEmpty("rel");
            data.Objects.Add(Obj("parent", 5f));
            data.Objects.Add(Obj("child", 1f, "parent"));
            var loaded = Load(data);

            // Something not in the document sits between the parent and the child.
            var child = loaded.FindById("child").transform;
            var group = new GameObject("group").transform;
            group.SetParent(loaded.FindById("parent").transform, false);
            group.localPosition = new Vector3(10f, 0f, 0f);
            child.SetParent(group, true);

            var saved = SceneSaver.Capture(loaded);
            var savedChild = saved.Objects.Find(o => o.Id == "child");
            Assert.AreEqual("parent", savedChild.ParentId);
            Assert.AreEqual(1f, savedChild.Transform.Position.X, 1e-4f);
        }

        [Test]
        public void Scene_objects_inside_an_asset_are_not_saved()
        {
            var data = SceneData.CreateEmpty("asset");
            var withAsset = Obj("house", 0f);
            withAsset.Asset = "house-model";
            data.Objects.Add(withAsset);
            var loaded = Load(data);

            var content = new GameObject("model").transform;
            content.SetParent(loaded.FindById("house").transform, false);
            var inner = new GameObject("door").AddComponent<SceneObject>();
            inner.Id = "door";
            inner.transform.SetParent(content, false);

            var saved = SceneSaver.Capture(loaded);
            Assert.IsNull(saved.Objects.Find(o => o.Id == "door"));
            Assert.IsNotNull(saved.Objects.Find(o => o.Id == "house"));
        }

        [Test]
        public void The_save_time_does_not_depend_on_the_culture()
        {
            var culture = Thread.CurrentThread.CurrentCulture;
            try
            {
                // Finnish once used '.' as the time separator.
                var custom = (CultureInfo)CultureInfo.GetCultureInfo("fi-FI").Clone();
                custom.DateTimeFormat.TimeSeparator = ".";
                Thread.CurrentThread.CurrentCulture = custom;
                var loaded = Load(SceneData.CreateEmpty("time"));
                StringAssert.IsMatch(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}Z$", SceneSaver.Capture(loaded).UpdatedAt);
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = culture;
            }
        }

        [Test]
        public void The_origin_scale_is_kept()
        {
            var data = SceneData.CreateEmpty("scale");
            data.Origin = new TransformData { Position = Vector3Data.Zero, Rotation = QuaternionData.Identity, Scale = new Vector3Data(2f, 2f, 2f) };
            var loaded = Load(data);
            var saved = SceneSaver.Capture(loaded);
            Assert.IsTrue(saved.Origin.Scale.HasValue);
            Assert.AreEqual(2f, saved.Origin.Scale.Value.X, 1e-5f);
        }

        [Test]
        public void Surface_meshes_go_with_the_scene()
        {
            var data = SceneData.CreateEmpty("mesh");
            var floor = Obj("floor", 0f);
            floor.Boundary = new List<Vector2Data> { new Vector2Data(0, 0), new Vector2Data(1, 0), new Vector2Data(1, 1) };
            data.Objects.Add(floor);
            var loaded = SceneLoader.Load(data, null, new SceneLoadOptions { BuildSurfaces = true, BuildColliders = true });
            var mesh = loaded.FindById("floor").GetComponent<MeshCollider>().sharedMesh;
            Assert.IsNotNull(mesh);
            loaded.Unload();
            Assert.IsTrue(mesh == null, "the surface mesh is destroyed with the scene");
        }
    }
}
