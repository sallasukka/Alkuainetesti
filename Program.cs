using System;
using System.Text.Json.Serialization;
namespace Alkuainetesti;

using Newtonsoft.Json;

public class Alkuainetesti
{
    static void Main(string[] args)
    {
        //ask the user if they want to play or check the results
        Console.WriteLine("Do you want to play (p) or check the results (t)?");

        //points are 0 in the beginning
        int points = 0;
        //ask the answer from user
        string? ans = Console.ReadLine();
        //make .txt to a list
        List<string> elements = File.ReadAllLines("alkuaineet.txt").ToList();
        //list of answers from the user
        List<string> answers = new List<string>();

        //if the user chooses p, program asks 5 elements (of 20 on the list)
        if (ans == "p")
        {
            Console.WriteLine("Write 5 elements");

            //loop until there are 5 elements on the list
            for (int i = 0; i < 5; i++)
            {
                //answer from the user
                string answer = Console.ReadLine()?.Trim() ?? string.Empty;

                //if empty, continue
                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.WriteLine("empty not allowed");
                    continue;
                }

                //if there's already an answer in answers-list, print that it is already used and continue
                if (answers.Contains(answer, StringComparer.OrdinalIgnoreCase))
                {
                    Console.WriteLine("already used");
                    continue;
                }

                //if there's already an answer in the elements-list, print that it is not on the list and continue
                if (!elements.Contains(answer, StringComparer.OrdinalIgnoreCase))
                {
                    Console.WriteLine("the answer is not on the list");
                    continue;
                }

                //if there's an answer on the elements-list, add it to the answers-list and add 1 to points 
                if (elements.Contains(answer, StringComparer.OrdinalIgnoreCase))
                {
                    Console.WriteLine("the answer is on the list");
                    answers.Add(answer);
                    points++;
                }
            }

            //print points and the amount of answers on the list
            Console.WriteLine("You got: " + points + " / 5");
        }

        //if the player plays, create tulokset.json and a repo, add results there
        if (ans == "p")
        {
            //results-list 
            List<int> results = new List<int>();

            //create folder for results.json
            string folderName = DateTime.Now.ToString("yyyy-MM-dd");
            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), folderName, "results.json");
            Directory.CreateDirectory(folderName);

            //read results if they exist 
            if (File.Exists(fullPath))
            {
                string existingJson = File.ReadAllText(fullPath);
                results = JsonConvert.DeserializeObject<List<int>>(existingJson) ?? new List<int>();
            }

            //add points to results-list
            results.Add(points);

            //create newJson of results-list
            string newJson = JsonConvert.SerializeObject(results, Formatting.Indented);
            File.WriteAllText(fullPath, newJson);
        }

        //if user chooses to check the results, program finds all tulokset.json, calculates average
        else if (ans == "t")
        {
            //list of all results this far
            List<int> allResults = new List<int>();

            // find all folders that are in the date format
            var folders = Directory.GetDirectories(Directory.GetCurrentDirectory());

            //go through results.json 
            foreach (var folder in folders)
            {
                string filePath = Path.Combine(folder, "results.json");

                //if results.json exists, deserialize list of results
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    var results = JsonConvert.DeserializeObject<List<int>>(json);

                    //if results are not null, create allResults list
                    if (results != null)
                        allResults.AddRange(results);
                }
            }

            //if there are no results, print no results
            if (allResults.Count == 0)
            {
                Console.WriteLine("No results found.");
                return;
            }

            //calculate average
            double average = allResults.Average();
            Console.WriteLine("Average score: " + average);
        }

    }
}
