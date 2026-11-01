//Module 7 Assignment - Dictionary Program
//
// This program stores mythical creatures and a list of each
// creature's special abilities. The user picks options from a
// menu, and a switch statement runs the matching task.


using System;
using System.Collections.Generic;

namespace DictionaryAssignment
{
    class Program
    {
        // The dictionary
        static Dictionary<string, List<string>> creatures = new Dictionary<string, List<string>>();

        // Tracks whether option 1 has already been used
        static bool hasPopulated = false;

        static void Main(string[] args)
        {
            bool running = true;

            // Menu for the user
            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== MYTHICAL CREATURE DICTIONARY =====");
                Console.WriteLine("1. Populate the Dictionary ");
                Console.WriteLine("2. Display Dictionary Contents");
                Console.WriteLine("3. Remove a Creature");
                Console.WriteLine("4. Add a New Creature and Ability");
                Console.WriteLine("5. Add an Ability to an Existing Creature");
                Console.WriteLine("6. Sort the Creatures");
                Console.WriteLine("7. Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                // Switch statement that runs what the user selected
                switch (choice)
                {
                    case "1":
                        PopulateDictionary();
                        break;
                    case "2":
                        DisplayDictionary();
                        break;
                    case "3":
                        RemoveKey();
                        break;
                    case "4":
                        AddNewKeyAndValue();
                        break;
                    case "5":
                        AddValueToExistingKey();
                        break;
                    case "6":
                        SortKeys();
                        break;
                    case "7":
                        Console.WriteLine("Goodbye!");
                        running = false;
                        break;
                    default:
                        // Runs if the user types anything other than 1-7.
                        Console.WriteLine("Invalid choice. Please enter 1 through 7.");
                        break;
                }
            }
        }


        // POPULATE THE DICTIONARY
        // Adds creatures and their abilities.
        // The hasPopulated flag makes sure this can only run one time.

        static void PopulateDictionary()
        {
            if (hasPopulated)
            {
                Console.WriteLine("The dictionary has already been populated. This can only be done once.");
                return;
            }

            AddIfMissing("Dragon", new List<string> { "Fire Breath", "Flight", "Treasure Hoarding" });
            AddIfMissing("Phoenix", new List<string> { "Rebirth from Ashes", "Flight", "Healing Tears" });
            AddIfMissing("Kraken", new List<string> { "Ink Cloud", "Ship Crushing", "Deep Sea Diving" });
            AddIfMissing("Unicorn", new List<string> { "Healing Horn", "Super Speed" });
            AddIfMissing("Griffin", new List<string> { "Flight", "Eagle Eyesight", "Guarding Gold" });

            hasPopulated = true;
            Console.WriteLine("The dictionary has been populated.");
        }

        // Helper for PopulateDictionary: only adds the creature if it
        // is not already in the dictionary.

        static void AddIfMissing(string creature, List<string> abilities)
        {
            if (!creatures.ContainsKey(creature))
            {
                creatures.Add(creature, abilities);
            }
        }


        // DISPLAY DICTIONARY CONTENTS
        // Uses a foreach loop over KeyValuePair to go through every entry


        static void DisplayDictionary()
        {
            if (creatures.Count == 0)
            {
                Console.WriteLine("The dictionary is empty. Choose option 1 first.");
                return;
            }

            Console.WriteLine("Dictionary Contents:");

            foreach (KeyValuePair<string, List<string>> pair in creatures)
            {
                Console.Write(pair.Key + ": ");

                // Inner loop prints each ability in this creature's list.
                foreach (string ability in pair.Value)
                {
                    Console.Write(ability + "  ");
                }
                Console.WriteLine();
            }
        }


        // REMOVE A KEY
        // User inputs a creatures name and it removes it, if not found it tells the user

        static void RemoveKey()
        {
            Console.Write("Enter the creature to remove: ");
            string creature = Console.ReadLine();

            if (creatures.ContainsKey(creature))
            {
                creatures.Remove(creature);
                Console.WriteLine(creature + " was removed.");
            }
            else
            {
                Console.WriteLine(creature + " was not found.");
            }
        }

        // ADD A NEW KEY AND VALUE
        // Adds a new creature with its first ability and checks for duplicates if user makes an error

        static void AddNewKeyAndValue()
        {
            Console.Write("Enter a new creature: ");
            string creature = Console.ReadLine();

            if (creatures.ContainsKey(creature))
            {
                Console.WriteLine(creature + " already exists. Use option 5 to add an ability.");
                return;
            }

            Console.Write("Enter an ability for " + creature + ": ");
            string ability = Console.ReadLine();

            creatures.Add(creature, new List<string> { ability });
            Console.WriteLine(creature + " was added with the ability " + ability + ".");
        }


        // ADD A VALUE TO AN EXISTING KEY
        // Adds another ability to a creature that is already in the dictionary

        static void AddValueToExistingKey()
        {
            Console.Write("Enter an existing creature: ");
            string creature = Console.ReadLine();

            if (creatures.ContainsKey(creature))
            {
                Console.Write("Enter the ability to add: ");
                string ability = Console.ReadLine();

                creatures[creature].Add(ability);
                Console.WriteLine(ability + " was added to " + creature + ".");
            }
            else
            {
                Console.WriteLine(creature + " was not found. Use option 4 to add it.");
            }
        }


        // SORT THE KEYS
        // Sorts in alphabetical order from A to Z

        static void SortKeys()
        {
            if (creatures.Count == 0)
            {
                Console.WriteLine("The dictionary is empty. Choose option 1 first.");
                return;
            }

            List<string> sortedKeys = new List<string>(creatures.Keys);
            sortedKeys.Sort();

            Console.WriteLine("Creatures sorted A-Z:");

            foreach (string creature in sortedKeys)
            {
                Console.Write(creature + ": ");
                foreach (string ability in creatures[creature])
                {
                    Console.Write(ability + "  ");
                }
                Console.WriteLine();
            }
        }
    }
}