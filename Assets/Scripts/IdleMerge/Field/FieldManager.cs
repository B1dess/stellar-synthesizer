using System.Collections.Generic;
using UnityEngine;
using IdleMerge.Systems;
using IdleMerge.Persistence;

namespace IdleMerge.Field
{
    public class FieldManager : MonoBehaviour
    {
        public static FieldManager Instance { get; private set; }

        [SerializeField] private RectTransform fieldRect;
        [SerializeField] private GameObject generatorObjectPrefab;

        private readonly List<GeneratorObject> _fieldObjects = new();

        public IReadOnlyList<GeneratorObject> FieldObjects => _fieldObjects;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }
        

        public GeneratorObject SpawnGenerator(ActiveGenerator gen, Vector2? anchoredPos = null)
        {
            if (generatorObjectPrefab == null)
            {
                Debug.LogError("[FieldManager] generatorObjectPrefab is not assigned.");
                return null;
            }

            var go = Instantiate(generatorObjectPrefab, fieldRect);
            var obj = go.GetComponent<GeneratorObject>();
            if (obj == null) obj = go.AddComponent<GeneratorObject>();

            obj.Initialize(gen, fieldRect);
            obj.SetAnchoredPosition(anchoredPos ?? GetRandomFieldPosition());
            _fieldObjects.Add(obj);
            return obj;
        }

        public void RemoveObject(GeneratorObject obj)
        {
            if (obj == null) return;
            _fieldObjects.Remove(obj);
            Destroy(obj.gameObject);
        }

        public void ClearAll()
        {
            foreach (var obj in _fieldObjects)
                if (obj != null)
                    Destroy(obj.gameObject);
            _fieldObjects.Clear();
        }
        

        public void LoadSavedGenerators(List<SavedGenerator> saved)
        {
            ClearAll();
            var activeGens = GeneratorSystem.Instance.ActiveGenerators;

            for (int i = 0; i < activeGens.Count; i++)
            {
                Vector2? pos = (i < saved.Count)
                    ? (Vector2?) new Vector2(saved[i].posX, saved[i].posY)
                    : null;

                var obj = SpawnGenerator(activeGens[i], pos);
                activeGens[i].FieldObject = obj != null ? obj.gameObject : null;
            }
        }

        public List<SavedGenerator> GetSaveData() =>
            GeneratorSystem.Instance.ToSaveData(_fieldObjects);
        

        public Vector2 GetRandomFieldPosition()
        {
            if (fieldRect == null) return Vector2.zero;
            Rect r = fieldRect.rect;
            float margin = 60f;
            float x = Random.Range(r.xMin + margin, r.xMax - margin);
            float y = Random.Range(r.yMin + margin, r.yMax - margin);
            return new Vector2(x, y);
        }
    }
}