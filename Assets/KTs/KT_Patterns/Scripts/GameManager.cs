using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace KTs.KT_Patterns.Scripts
{
    [Serializable]
    public struct Team
    {
        public string name;
        public Color color;
        public int unitsAmount;
        public UnitStats stats;
        [SerializeReference, SubclassSelector]
        public IUnitStrategy strategy;
    }

    public class Grid
    {
        public Grid(Vector4[] obstacles)
        {
            this.obstacles = obstacles;
        }

        public Vector4[] obstacles;

        //        (0; 1)
        // grid = (0; 1)
        // dictionary key = position x and y or ranges
    }

    public class GameManager : MonoBehaviour
    {
        [SerializeField] private UnitView _unitViewPrefab;
        [SerializeField] private Team[] _teams;
        [SerializeField] private float _area;

        private readonly List<UnitModel> _activeUnits = new();

        private Grid _grid;

        private void Start()
        {
            StartCoroutine(StartingRoutine());
            return;

            IEnumerator StartingRoutine()
            {
                var halfSize = _area / 2;
                var delay = 1f;
                foreach (var team in _teams)
                {
                    for (var i = 0; i < team.unitsAmount; i++)
                    {
                        yield return new WaitForSeconds(delay);
                        delay *= .7f;

                        var view = _unitViewPrefab.Clone();
                        view.transform.position = new Vector3(Random.Range(-halfSize, halfSize), 1,
                            Random.Range(-halfSize, halfSize));
                        var model = new UnitModel(view, team.strategy, team.stats);
                        var controller = new UnitController(view, model);
                        view.Init(controller, team);
                        view.Appearance();

                        _activeUnits.Add(model);
                    }
                }
            }
        }


        private void Update()
        {
            foreach (var activeUnit in _activeUnits)
            {
                activeUnit.Tick();
            }

            foreach (var team in _teams)
            {
                team.strategy.Context = new GameContext
                {
                    units = _activeUnits,
                };
            }
        }
    }
}