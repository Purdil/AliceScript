using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.PathFinder
{
    [CreateAssetMenu(fileName = "BakedData", menuName = "SO/Path/BakedData", order = 0)]
    public class BakedDataSo : ScriptableObject
    {
        public List<NodeData> points = new List<NodeData>();

        private Dictionary<Vector3Int, NodeData> _pointDict; //빠르게 포인트들을 찾기 위해서 사용

        private void OnEnable()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (_pointDict == null || _pointDict.Count != points.Count)
                _pointDict = points.ToDictionary(node => node.cellPosition);
        }

        public void ClearPoints() => points?.Clear();

        public void AddPoint(Vector3 worldPosition, Vector3Int cellPosition)
        {
            points.Add(new NodeData(worldPosition, cellPosition));
        }

        public bool HasNode(Vector3Int cellPosition)
            => _pointDict != null && _pointDict.ContainsKey(cellPosition);

        public bool TryGetNode(Vector3Int cellPosition, out NodeData nodeData)
        {
            if (HasNode(cellPosition))
            {
                nodeData = _pointDict[cellPosition];
                return true;
            }

            nodeData = default;
            return false;
        }
    }
}