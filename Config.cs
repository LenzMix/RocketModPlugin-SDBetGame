using Rocket.API;
using System.Collections.Generic;
using UnityEngine;

namespace SDBetSystem
{
    public class Config : IRocketPluginConfiguration, IDefaultable
    {
        public void LoadDefaults()
        {
            this.UI = 45111;
            this.BlackRed = 2f;
            this.Zero = 10f;
            this.Number = 5f;
            this.OneOfTree = 3f;
            this.MaxBets = 3;
            this.time = 60;
        }

        public ushort UI;
        public float BlackRed;
        public float Zero;
        public float Number;
        public float OneOfTree;
        public float EvenOrNot;
        public int MaxBets;
        public int time;
    }

    public class Reward
    {
        public string Name;
        public List<string> Rewards;
    }

    public class Loc
    {
        public string Name;
        public Vector3 pos;
        public float radius;
    }
}