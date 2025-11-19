namespace Kiszh2CS08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayerManager manager = new PlayerManager("players.json");

            try
            {
                Console.WriteLine("\nMost goals below age\n");
                foreach (int age in new List<int> { 30, 25, 22})
                {
                    Player? player = manager.MostGoalsBelowAge(age);
                    if (player == null) { Console.WriteLine($"No players below age {age}"); }
                    else Console.WriteLine($"{player.Name} has the most goals ({player.TotalGoals}) below age {age}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                Console.WriteLine("\nTeams of seasons\n");
                foreach (int year in new List<int> { 2017, 2020, 2024 })
                {
                    List<string> teamNames = manager.AllTeamsOfSeason(year);
                    Console.WriteLine($"{year} : {string.Join(" ; ", teamNames.Order())}\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            try
            {
                Console.WriteLine("\nPlayer team statistics\n");
                foreach (var name in new List<string> { "James Novak", "Daniel Scott", "Samuel Diaz", "Noah Martinez" })
                {
                    var result = manager.TeamListOfPLayer(name);
                    Console.WriteLine($"Teams of {name}:");
                    foreach (var (teamname, years) in result)
                    {
                        Console.WriteLine($"  {teamname} : {years} years");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
