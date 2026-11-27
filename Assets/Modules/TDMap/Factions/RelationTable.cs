using System.Collections.Generic;
using UnityEngine;

public class RelationTable : MonoBehaviour
{
    private Dictionary<FactionName, Faction> factions = new Dictionary<FactionName, Faction>();

    private void Awake()
    {
        AddFaction(new FactionBuilder(FactionName.Enemy)
            .SetEnemy(FactionName.Catle)
            .Build());
        AddFaction(new FactionBuilder(FactionName.Catle)
            .SetEnemy(FactionName.Enemy)
            .Build());
        AddFaction(new FactionBuilder(FactionName.Tower)
            .SetEnemy(FactionName.Enemy)
            .Build());
    }

    private void AddFaction(Faction faction)
    {
        factions.Add(faction.name, faction);
    }

    public bool IsEnemy(FactionName myFaction, FactionName targetFaction)
    {
        if (factions.ContainsKey(myFaction))
        {
            return factions[myFaction].enemyList.Contains(targetFaction);
        }
        else
        {
            return false;
        }
    }

    private class Faction
    {
        public FactionName name;
        public HashSet<FactionName> enemyList;

        public Faction(FactionName name)
        {
            this.name = name;
        }

        public Faction(FactionName name, HashSet<FactionName> enemyList) : this(name)
        {
            this.enemyList = enemyList;
        }
    }

    private class FactionBuilder
    {
        private Faction faction;

        public FactionBuilder(FactionName relation) {
            faction = new Faction(relation);
            faction.enemyList = new HashSet<FactionName>();
        }

        public FactionBuilder SetEnemy(FactionName factionName) {
            faction.enemyList.Add(factionName);
            return this;
        }

        public Faction Build() {
            Faction result = faction;
            faction = null;
            return result;
        }
    }
}
