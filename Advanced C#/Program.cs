namespace Advanced_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Q1
           
            List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

            
            Console.WriteLine("Original Grades:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            Console.WriteLine($"Count: {grades.Count}");
            Console.WriteLine($"First Grade: {grades.First()}");
            Console.WriteLine($"Last Grade: {grades.Last()}");

            // 3. Sort grades ascending
            grades.Sort();

            Console.WriteLine("\nSorted Grades (Ascending):");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

            // 4. Get the first grade above 90
            int firstAbove90 = grades.First(g => g > 90);

            Console.WriteLine($"\nFirst Grade Above 90: {firstAbove90}");

            // 5. Get all grades below 75
            List<int> failingGrades = grades
                .Where(g => g < 75)
                .ToList();

            Console.WriteLine("\nFailing Grades:");

            foreach (int grade in failingGrades)
            {
                Console.WriteLine(grade);
            }

           
            grades.RemoveAll(g => g < 75);

            Console.WriteLine("\nGrades After Removing Failures:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }

           
            bool hasPerfectScore = grades.Any(g => g == 100);

            Console.WriteLine($"\nAny Grade Equals 100? {hasPerfectScore}");

           
            List<string> gradeDescriptions = grades
                .Select(g => $"Grade: {g}")
                .ToList();

            Console.WriteLine("\nGrade Descriptions:");

            foreach (string description in gradeDescriptions)
            {
                Console.WriteLine(description);
            }


            #endregion

            /////////////////////////////////////////////
            #region Q2


            SortedDictionary<int, string> players =
                new SortedDictionary<int, string>();

            
            players.Add(500, "Ahmed");
            players.Add(200, "Sara");
            players.Add(800, "Ali");
            players.Add(350, "Mona");

            
            Console.WriteLine("All Players:");

            foreach (var player in players)
            {
                Console.WriteLine($"Score: {player.Key}, Name: {player.Value}");
            }

       
            var firstPlayer = players.First();

            Console.WriteLine("\nFirst Key: " + firstPlayer.Key);
            Console.WriteLine("First Value: " + firstPlayer.Value);

           
            bool exists = players.ContainsKey(500);

            Console.WriteLine("\nDoes score 500 exist? " + exists);

         
            if (players.TryGetValue(999, out string playerName))
            {
                Console.WriteLine("Player with score 999: " + playerName);
            }
            else
            {
                Console.WriteLine("No player found with score 999.");
            }

            
            players.Remove(200);

            Console.WriteLine("\nUpdated Players:");

            foreach (var player in players)
            {
                Console.WriteLine($"Score: {player.Key}, Name: {player.Value}");
            }
            #endregion

            //////////////////////////////////////
            ///

            #region Q3
           
            Dictionary<string, string> contacts = new Dictionary<string, string>
        {
            { "Ahmed", "01012345678" },
            { "Sara", "01123456789" },
            { "Ali", "01234567890" },
            { "Mona", "01567890123" }
        };

            
            contacts["Omar"] = "01098765432";

            Console.WriteLine("After adding Omar:");
            foreach (var contact in contacts)
            {
                Console.WriteLine($"{contact.Key} : {contact.Value}");
            }

            try
            {
                contacts.Add("Ahmed", "01999999999");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("\nAdd() Error: " + ex.Message);
            }

            bool added = contacts.TryAdd("Sara", "01888888888");

            Console.WriteLine("\nTryAdd() succeeded? " + added);

            // 5. Search for a contact that doesn't exist
            bool found = contacts.ContainsKey("Khaled");

            Console.WriteLine("\nDoes Khaled exist? " + found);

            // 6. Get a contact with a fallback of "Not Found"
            string phone = contacts.GetValueOrDefault(
                "Khaled", "Not Found");

            Console.WriteLine("Khaled's Phone: " + phone);

           
            Console.WriteLine("\nAll Contact Names:");

            Console.WriteLine(string.Join(", ", contacts.Keys));

           
            Console.WriteLine("\nAll Phone Numbers:");

            Console.WriteLine(string.Join(", ", contacts.Values));
            #endregion

            ////////////////////////////////////////////////////
            #region Q4

            // 1. Create a HashSet with case-insensitive comparer
            HashSet<string> emails = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase
            );

            // 2. Add emails
            emails.Add("ahmed@test.com");
            emails.Add("AHMED@test.com");
            emails.Add("sara@test.com");
            emails.Add("Sara@Test.Com");

            // 3. Print Count
            Console.WriteLine("Email Count: " + emails.Count);

            Console.WriteLine("\nStored Emails:");

            foreach (string email in emails)
            {
                Console.WriteLine(email);
            }

            // Only 2 emails are stored because
            // HashSet ignores uppercase/lowercase differences.

            // 4. Create two sets
            HashSet<int> setA = new HashSet<int>
        {
            1, 2, 3, 4, 5
        };

            HashSet<int> setB = new HashSet<int>
        {
            4, 5, 6, 7, 8
        };

            // 5. UnionWith
            HashSet<int> union = new HashSet<int>(setA);

            union.UnionWith(setB);

            Console.WriteLine("\nUnion:");
            Console.WriteLine(string.Join(", ", union));

            // IntersectWith
            HashSet<int> intersection = new HashSet<int>(setA);

            intersection.IntersectWith(setB);

            Console.WriteLine("\nIntersection:");
            Console.WriteLine(string.Join(", ", intersection));

            // ExceptWith
            HashSet<int> difference = new HashSet<int>(setA);

            difference.ExceptWith(setB);

            Console.WriteLine("\nDifference (A - B):");
            Console.WriteLine(string.Join(", ", difference));

            // 6. IsSubsetOf
            HashSet<int> smallSet = new HashSet<int>
        {
            1, 2
        };

            bool result = smallSet.IsSubsetOf(setA);

            Console.WriteLine("\nIs {1, 2} a subset of Set A? " + result);

            #endregion
            ////////////////////////////////////
            #region Q5 

            // Create a Queue of documents
            Queue<string> documents = new Queue<string>();

            // Add 5 documents using Enqueue()
            documents.Enqueue("Report.pdf");
            documents.Enqueue("Invoice.pdf");
            documents.Enqueue("Letter.docx");
            documents.Enqueue("Resume.pdf");
            documents.Enqueue("Photo.jpg");

            // 1. Print queue contents and Count
            Console.WriteLine("Documents in Queue:");

            foreach (string document in documents)
            {
                Console.WriteLine(document);
            }

            Console.WriteLine("Count: " + documents.Count);

            // 2. Peek: See the next document without removing it
            string nextDocument = documents.Peek();

            Console.WriteLine("\nNext Document: " + nextDocument);

            // Check Count to demonstrate Peek doesn't remove anything
            Console.WriteLine("Count after Peek: " + documents.Count);

            // 3. Process the queue using Dequeue()
            Console.WriteLine("\nProcessing Documents:");

            while (documents.Count > 0)
            {
                string document = documents.Dequeue();

                Console.WriteLine("Printing: " + document);
            }

            Console.WriteLine("\nQueue Count: " + documents.Count);

            // 4. TryDequeue on the empty queue
            bool success = documents.TryDequeue(out string res);

            Console.WriteLine("\nTryDequeue Successful? " + success);

            if (success)
            {
                Console.WriteLine("Printing: " + res);
            }
            else
            {
                Console.WriteLine("Queue is empty. No document to print.");
            }
            #endregion

            /////////////////////////////////
            #region Q6
            
            Stack<string> browserHistory = new Stack<string>();

           
            browserHistory.Push("google.com");
            browserHistory.Push("github.com");
            browserHistory.Push("stackoverflow.com");
            browserHistory.Push("youtube.com");
            browserHistory.Push("claude.ai");

            
            Console.WriteLine("Current Page: " + browserHistory.Peek());

            
            Console.WriteLine("\nGoing Back:");

            for (int i = 0; i < 3; i++)
            {
                string leavingPage = browserHistory.Pop();

                Console.WriteLine("Leaving: " + leavingPage);
            }

            
            Console.WriteLine("\nCurrent Page After Going Back: "
                + browserHistory.Peek());

            // 5. Try TryPop on an empty stack
            // First, empty the remaining stack
            browserHistory.Clear();

            bool suc = browserHistory.TryPop(out string page);

            Console.WriteLine("\nTryPop Successful? " + suc);

            if (suc)
            {
                Console.WriteLine("Leaving: " + page);
            }
            else
            {
                Console.WriteLine("Stack is empty. No page to go back to.");
            }
            #endregion



        }
    }
}
