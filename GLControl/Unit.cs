using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;

using OpenTK.Mathematics;
using Tile = GLControl.Map.Tile;

namespace GLControl
{
    internal class Unit
    {
        private Vector3 worldPos;

        private Tile CurrentTile;
        private List<Tile> moveQueue;
        private Model Model;
        private Map Map;

        public float timer;
        private int org;

        public Unit(Tile currentTile, Model model, Map map) 
        {
            Model = model;
            Map = map;
            CurrentTile = currentTile;

            worldPos = currentTile.GetWorldPosition();
            moveQueue = new List<Tile>();

            org = 5;
        }

        public void SetWorldPosition(Vector3 worldPos) { this.worldPos = worldPos; }
        public void SetTile(Tile tile) { this.CurrentTile = tile; }
        public void SetMoveQueue(List<Tile> moveQueue) {  this.moveQueue = moveQueue; }
        public void SetOrg(int org)
        {
            if (org < 0 || org > 5)
                throw new ArgumentOutOfRangeException();
            else
                this.org = org;
        }

        public int GetOrg() { return this.org; }
        public Model GetModel() { return Model; }
        public Tile GetTile() { return CurrentTile; }
        public List<Tile> GetMoveQueue() { return moveQueue; }
        public Vector3 GetWorldPosition() { return CurrentTile.GetWorldPosition(); }
    }

}
