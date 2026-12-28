using Assets.Algorithms;
using Assets.Controllers;
using Assets.Enums;
using UnityEngine;

namespace Assets.Managers
{
    public class MainManager : MonoBehaviour
    {
        public static CanvasManager CanvasManager;
        public static CameraManager CameraManager;
        public static MapController MapController;
        private static GameModeEnum gameMode;
        public static GameModeEnum GameMode
        {
            get
            {
                return gameMode;
            }
            set
            {
                gameMode = value;
            }
        }
        private static AlgothitmEnum algothitmEnum;
        public static AlgothitmEnum AlgothitmEnum
        {
            get
            {
                return algothitmEnum;
            }
            set
            {
                algothitmEnum = value;
                ChooseAlgorithm(value);
            }
        }

        private static void ChooseAlgorithm(AlgothitmEnum value)
        {
            switch (value)
            {
                case AlgothitmEnum.DIJKSTRA:
                    Algorithm = new Dijkstra();
                    break;
                case AlgothitmEnum.BELLMAN_FORD:
                    Algorithm = new BellmanFord();
                    break;
                default:
                    break;
            }
        }
        public static bool ExecuteAlgorithm()
        {
            return Algorithm.FindShortestPath(MapController.ActiveMap);
        }
        private static BaseAlgorithm agorithm;
        public static BaseAlgorithm Algorithm
        {
            get
            {
                return agorithm;
            }
            set
            {
                agorithm = value;
            }
        }

        void Awake()
        {
            LoadManagers();
        }

        private void LoadManagers()
        {
            CanvasManager = GetComponent<CanvasManager>();
            CameraManager = GetComponent<CameraManager>();
            MapController = GetComponent<MapController>();
        }
    }
}
