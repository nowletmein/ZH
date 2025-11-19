using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Kiszh2CS08
{
    public class HistoryItem
    {
        public string TeamName { get; set; } = "";
        public int FromYear { get; set; }
        public int ToYear { get; set; }
    }
    public class Player
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public int TotalGames { get; set; }
        public int TotalGoals { get; set; }
        public List<HistoryItem> TeamHistory { get; set; } = new();
    }
    public class PlayerManager
    {
        private List<Player> _players;
        public PlayerManager(string filename)
        {
            string content = File.ReadAllText(filename);
            _players = JsonSerializer.Deserialize<List<Player>>(content) ?? [];
        }

        public Player? MostGoalsBelowAge(int age)
        {
            return _players.Where(x => x.Age < age).MaxBy(x => x.TotalGoals) ?? null;
        }

        public List<string> AllTeamsOfSeason(int year)
        {
            return _players.SelectMany(p => p.TeamHistory.Where(h => h.FromYear <= year && h.ToYear > year)).Select(p => p.TeamName).Distinct().ToList();
            
        }

        public Dictionary<string, int> TeamListOfPLayer(string playerName)
        {
            return _players.Where(x => x.Name == playerName)
            .SelectMany(x => x.TeamHistory)
            .GroupBy(x => x.TeamName).ToDictionary(
                y => y.Key,
                y => y.Sum(x => x.ToYear - x.FromYear)

            );
            throw new NotImplementedException();
        }

        public Dictionary<string, double> GoalsPergame()
        {
            return _players.ToDictionary(x => x.Name, x => (double)x.TotalGames / x.TotalGoals);
        }
        public List<string> playersOverAge()
        {
            return _players.Where(x => x.Age > 30).Select(x => x.Name).ToList();
        }
        public List<string> playerGoalOverHundred()
        {
            return _players.Where(x => x.TotalGoals > 100).Select(x => x.Name).ToList();
        }
        public List<string> currentWestHavenUnited()
        {
            return _players.Where(p => p.TeamHistory.Any(t => t.TeamName == "Westhaven United" && t.ToYear == 2025)).Select(p => p.Name).ToList(); 
        }
        public List<string> allPlayersforCityFC()
        {
            return _players.Where(x => x.TeamHistory.Any(y => y.TeamName == "Granite City FC")).Select(x => x.Name).ToList();
        }
        public List<string> playersOrderedbygoals()
        {
            return _players.OrderByDescending(x => x.TotalGoals).Select(x => x.Name).ToList();
        }
        public List<string> firstPlayersOF(string team)
        {
            return _players.Where(x => x.TeamHistory.FirstOrDefault().TeamName == team).Select(x => x.Name).ToList();
        }
        public List<string> sameTeamMoreTimes()
        {
            return _players.Where(x => x.TeamHistory.GroupBy(y => y.TeamName).Any(z => z.Count() > 1)).Select(x => x.Name).ToList();
        }
        public Dictionary<string, int> allYears()
        {
            return _players.ToDictionary(x => x.Name, x => x.TeamHistory.Sum(y => y.ToYear - y.FromYear));
        }
        public List<string> swichedLeastFiveTimes()
        {
            return _players.Where(x => x.TeamHistory.Count() >= 5).Select(x => x.Name).ToList();   
        }
        
    }
}
