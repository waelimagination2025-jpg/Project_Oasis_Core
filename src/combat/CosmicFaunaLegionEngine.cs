using Godot;
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Oasis.Combat
{
    public enum LegionCommandType { Follow_And_Guard, Assault_Target, Hold_Position }

    public partial class CosmicFaunaLegionEngine : Node2D
    {
        [Signal] public delegate void LegionCommandIssuedEventHandler(int commandIndex, string commandName, int unitCount);

        private string _dbPath;
        private readonly List<CharacterBody2D> _activeLegionUnits = new List<CharacterBody2D>();

        public override void _Ready()
        {
            _dbPath = System.IO.Path.Combine(OS.GetUserDataDir(), "oasis_master_save.db");
        }

        public void IssueLegionTacticalCommand(LegionCommandType command, Vector2 targetGlobalPosition)
        {
            foreach (var beastNode in _activeLegionUnits)
            {
                if (GodotObject.IsInstanceValid(beastNode))
                {
                    beastNode.Call("CalculateAvoidancePath", targetGlobalPosition);
                }
            }
            EmitSignal("LegionCommandIssued", (int)command, command.ToString(), _activeLegionUnits.Count);
            GD.Print($"[LegionEngine] ⚔️ تم توجيه فيلق الحيوانات والطيور لتنفيذ مناورة: {command.ToString()}");
        }
    }
}
