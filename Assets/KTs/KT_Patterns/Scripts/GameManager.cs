using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public class Team
    {
        public string Name;
        public Color Color;
        public int UnitsAmount;
        public UnitStats Stats;
        [SerializeReference, SubclassSelector]
        public IUnitStrategy Strategy;
    }

    public class Grid
    {
        public Grid(Vector4[] obstacles)
        {
            this.obstacles = obstacles;
        }

        // Each obstacle is an axis-aligned rectangle on the XZ plane:
        // x, y = min corner; z, w = max corner.
        public Vector4[] obstacles;
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private UnitView _unitViewPrefab;
        [SerializeField] private Team[] _teams;
        [SerializeField] private float _area;
        [SerializeField] private float _spawnYPos;
        [SerializeField] private float _spawnSpacing = 1.5f;
        [Tooltip("Obstacle rectangles on the XZ plane: X/Y = min corner, Z/W = max corner.")]
        [SerializeField] private Vector4[] _obstacles = Array.Empty<Vector4>();
        [SerializeField] private RetryView _retryView;

        private readonly List<UnitController> _activeUnits = new();
        private readonly List<UnitModel> _activeModels = new();
        private readonly List<Vector3> _usedSpawnPositions = new();

        private Grid _grid;

        private bool _isPaused = true;
        private bool _isEncounterOver;

        private void Start()
        {
            _grid = new Grid(_obstacles ?? Array.Empty<Vector4>());

            if (_retryView != null)
            {
                _retryView.Hide();
                _retryView.RetryRequested += Retry;
            }

            StartCoroutine(SpawnTeams());
        }

        private void OnDestroy()
        {
            if (_retryView != null)
                _retryView.RetryRequested -= Retry;
        }

        private IEnumerator SpawnTeams()
        {
            var halfSize = _area / 2;
            var delay = .1f;
            foreach (var team in _teams)
            {
                for (var i = 0; i < team.UnitsAmount; i++)
                {
                    yield return new WaitForSeconds(delay);

                    var position = GetSpawnPosition(halfSize);
                    var view = _unitViewPrefab.Clone();
                    view.transform.position = position;

                    var model = new UnitModel(team, position);
                    var controller = new UnitController(view, model);
                    controller.Init(halfSize);

                    _activeUnits.Add(controller);
                }
            }

            _isPaused = false;
        }

        private Vector3 GetSpawnPosition(float halfSize)
        {
            const int maxAttempts = 50;

            for (var attempt = 0; attempt < maxAttempts; attempt++)
            {
                var position = new Vector3(Random.Range(-halfSize, halfSize), _spawnYPos,
                    Random.Range(-halfSize, halfSize));
                if (IsSpawnPositionFree(position))
                    return Remember(position);
            }

            var step = Mathf.Max(_spawnSpacing, 0.1f);
            for (var x = -halfSize; x <= halfSize; x += step)
            {
                for (var z = -halfSize; z <= halfSize; z += step)
                {
                    var position = new Vector3(x, _spawnYPos, z);
                    if (IsSpawnPositionFree(position))
                        return Remember(position);
                }
            }

            return Remember(new Vector3(Random.Range(-halfSize, halfSize), _spawnYPos,
                Random.Range(-halfSize, halfSize)));
        }

        private bool IsSpawnPositionFree(Vector3 position)
        {
            var minDistanceSqr = _spawnSpacing * _spawnSpacing;
            foreach (var usedPosition in _usedSpawnPositions)
            {
                if ((usedPosition - position).sqrMagnitude < minDistanceSqr)
                    return false;
            }

            if (_grid?.obstacles == null)
                return true;

            var margin = _spawnSpacing * 0.5f;
            foreach (var obstacle in _grid.obstacles)
            {
                if (position.x > obstacle.x - margin && position.x < obstacle.z + margin &&
                    position.z > obstacle.y - margin && position.z < obstacle.w + margin)
                    return false;
            }

            return true;
        }

        private Vector3 Remember(Vector3 position)
        {
            _usedSpawnPositions.Add(position);
            return position;
        }


        private void Update()
        {
            if (_isPaused)
                return;

            _activeModels.Clear();
            foreach (var unit in _activeUnits)
                _activeModels.Add(unit.Model);

            var context = new GameContext
            {
                Units = _activeModels,
                Grid = _grid,
            };

            foreach (var team in _teams)
            {
                if (team.Strategy != null)
                    team.Strategy.Context = context;
            }

            for (var i = _activeUnits.Count - 1; i >= 0; i--)
            {
                _activeUnits[i].Tick();
            }

            for (var i = _activeUnits.Count - 1; i >= 0; i--)
            {
                if (_activeUnits[i].Model.IsAlive)
                    continue;

                _activeUnits[i].Dispose();
                _activeUnits.RemoveAt(i);
            }

            if (!_isEncounterOver && IsEncounterOver())
            {
                _isEncounterOver = true;
                _isPaused = true;
                _retryView?.Show();
            }
        }

        private bool IsEncounterOver()
        {
            Team remainingTeam = null;
            foreach (var unit in _activeUnits)
            {
                if (!unit.Model.IsAlive)
                    continue;

                if (remainingTeam == null)
                {
                    remainingTeam = unit.Model.Team;
                }
                else if (remainingTeam != unit.Model.Team)
                {
                    return false;
                }
            }

            return true;
        }

        private void Retry()
        {
            StopAllCoroutines();

            foreach (var unit in _activeUnits)
            {
                unit.Dispose();
                unit.View.Release();
            }

            _activeUnits.Clear();
            _activeModels.Clear();
            _usedSpawnPositions.Clear();

            _retryView?.Hide();
            _isEncounterOver = false;
            _isPaused = true;

            StartCoroutine(SpawnTeams());
        }
    }
}