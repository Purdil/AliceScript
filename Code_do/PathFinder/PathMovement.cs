using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Code.PathFinder
{
    [RequireComponent(typeof(PathAgent))]
    public class PathMovement : MonoBehaviour, IComponent
    {
        [SerializeField] private PathAgent pathAgent;
        [SerializeField] private int maxPathCount = 100;
        [SerializeField] private Tilemap baseTileMap;

        private TurnManager _turnManager;
        private Vector3[] _path;
        private int _currentPathIndex;
        private Vector3 _nextPoint;
        private int _pathCount;
        private Agent _owner;
        private AgentMover _mover;
        private Vector2 _beforePosition;
        private AgentWho who;

        public bool IsArrived { get; private set; }
        public bool IsPathFailed { get; private set; }
        public bool IsPathPending { get; private set; }
        public bool IsStop { get;set; }


       

       
        public void Initialize(Agent agent)
        {
            _owner = agent;
            _path = new Vector3[maxPathCount];
            _mover = _owner.GetCompo<AgentMover>();
            _turnManager = FindAnyObjectByType<TurnManager>();
            
        }
     
        
       

        public bool SetDestination(Vector3 destination)
        {
            Debug.Log("디랙션 세팅");
            Vector3Int startCell = baseTileMap.WorldToCell(transform.position);
            Vector3Int endCell = baseTileMap.WorldToCell(destination);
            IsArrived = false;
            IsPathFailed = false;
            IsPathPending = true;
            _beforePosition = _owner.transform.position;
    
     
            _pathCount = pathAgent.GetPath(startCell, endCell, _path,_owner._who);

            if (_pathCount <= 0)
            {
                IsPathFailed = true;
            }
            else                                       
            {
                _currentPathIndex = 0;
            }
            IsPathPending = false;

            
           
            return true;
        }

        public int CheakCanMove(Vector3 destination)
        {
            Vector3Int startCell = baseTileMap.WorldToCell(transform.position);
            Vector3Int endCell = baseTileMap.WorldToCell(destination);
            int PATH = pathAgent.GetPath(startCell, endCell, _path,_owner._who);
            return PATH;
        }
        private void Update()
        {
            if (IsStop) return;
            if (_currentPathIndex >= _pathCount) return;

            if (CheckArrived() == false)
            {
          
                Vector2 directionn = _path[_currentPathIndex] - _owner.transform.position;
                _mover.SetMovementInput(directionn);
            }
            else
            {
                _mover.StopImmediately();
                Debug.Log("Stop");
                _turnManager.NextTurn?.Invoke();
            }
        }

        private bool CheckArrived()
        {
            Vector2 destination = _path[_currentPathIndex];
            Vector2 currentPosition = _owner.transform.position;
            Vector2 beforeDirection = (destination - _beforePosition).normalized;
            Vector2 currentDirection = (destination - currentPosition).normalized;
            _beforePosition = currentPosition;

            if (Vector2.Dot(beforeDirection, currentDirection) <= 0 || Vector2.Distance(destination , currentPosition) < 0.01f)
            {
                _currentPathIndex++;
                if (_currentPathIndex >= _pathCount)
                    IsArrived = true;
               return IsArrived;
            }
            return false;      
                

        }

        private void OnDrawGizmos()
        {
            if (_pathCount <= 0) return;

            for (int i = 0; i < _pathCount - 1; i++)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawSphere(_path[i], 0.25f); 
                Gizmos.DrawLine(_path[i], _path[i+1]);
            }
            Gizmos.DrawSphere(_path[_pathCount - 1], 0.25f);
        }

    }
}