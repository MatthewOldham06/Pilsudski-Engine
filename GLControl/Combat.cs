using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

using Tile = GLControl.Map.Tile;
using Vector3 = OpenTK.Mathematics.Vector3;

namespace GLControl
{
    internal class Combat
    {
        private Random dice;

        private Tile tile;
        private Unit attackingUnit, defendingUnit;

        private Vector3 worldPos;

        public float timer;

        public Combat(Tile tile, ref Unit atttackingUnit, ref Unit defendingUnit) 
        {
            this.tile = tile;
            this.attackingUnit = atttackingUnit;
            this.defendingUnit = defendingUnit;

            //Generating midpoint
            Vector3 friendlyWorldPos = atttackingUnit.GetWorldPosition();
            Vector3 enemyWorldPos = defendingUnit.GetWorldPosition();
            worldPos = new Vector3((friendlyWorldPos.X + enemyWorldPos.X) / 2, (friendlyWorldPos.Y + enemyWorldPos.Y) / 2, 0);

            dice = new Random();
        }

        public Vector3 GetWorldPos() {  return worldPos; }

        public ref Unit Roll()
        {
            //Generating 3 attacking rolls, attackers advantage is having 3 dice
            //Highest roll is used
            int[] attackingRolls = { dice.Next(1, 6), dice.Next(1, 6), dice.Next(1, 6) };
            int attackingRoll = HighestRoll(attackingRolls);

            //Generating 2 defensive rolls, and using highest roll
            int[] defendingRolls = { dice.Next(1, 6), dice.Next(1, 6) };
            int defendingRoll = HighestRoll(defendingRolls);

            //Defenders advantage is winning if there is a tie
            //Otherwise, higher roll wins
            if (attackingRoll > defendingRoll)
                return ref defendingUnit;
            else return ref attackingUnit;
        }

        private int HighestRoll(int[] rolls)
        {
            //Bubble sort to find the greatest roll
            bool sorted = false;
            while (!sorted)
            {
                bool swapped = false;
                for (int i = 0; i < rolls.Length - 1; i++)
                {
                    if (rolls[i] > rolls[i + 1])
                    {
                        int temp = rolls[i + 1];
                        rolls[i + 1] = rolls[i];
                        rolls[i] = temp;
                        swapped = true;
                    }
                }
                if (!swapped)
                    sorted = true;
            }
            return rolls[rolls.Length - 1];
        }
    }
}
