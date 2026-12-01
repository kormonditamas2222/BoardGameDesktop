using System;
using System.Collections.Generic;
using System.Text;

namespace BoardGameDesktop
{
    internal class BoardGame
    {
        int id;
        string name;
        string category;
        int players;

        public BoardGame(int id, string name, string category, int players)
        {
            this.id = id;
            this.name = name;
            this.category = category;
            this.players = players;
        }

        public int Id { get => id; }
        public string Name { get => name; }
        public string Category { get => category; }
        public int Players { get => players; }
    }
}
