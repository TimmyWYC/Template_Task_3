using System.Diagnostics.Tracing;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while (running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // TODO:
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.
        products["COFFEE"] = new Product("COFFEE", "Coffee", 1.00m, 100);
        products["TEA"] = new Product("TEA", "Tea", 2.00m, 100);
        products["MILK"] = new Product("MILK", "Milk", 3.00m, 100);
        products["BUTTER"] = new Product("BUTTER", "Butter", 4.00m, 100);
        products["SUGAR"] = new Product("SUGAR", "Sugar", 5.00m, 100);
        products["HONEY"] = new Product("HONEY", "Honey", 6.00m, 100);
        products["CHICKEN"] = new Product("CHICKEN", "Chicken", 7.00m, 100);
        products["EGG"] = new Product("EGG", "Egg", 8.00m, 100);
        products["PUDDING"] = new Product("PUDDING", "Pudding", 9.00m, 100);
        products["CREAM"] = new Product("CREAM", "Cream", 10.00m, 100);
    }

    static void PrintProducts()
    {
        // TODO:
        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock
        decimal sumStockValue = 0;
        Console.WriteLine("=== Produkter ===");

        foreach (var product in products)
        {
            sumStockValue += product.Value.Price * product.Value.Stock;
            Console.WriteLine($"{product.Value.Name + ":",-20} {product.Value.Price + "kr",-10} Lager: {product.Value.Stock,-10} Lagervärde: {product.Value.Price * product.Value.Stock}");
        }

        Console.WriteLine($"Totalt lagervärde: {sumStockValue}kr");

        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine("Svar: Dictionary har tidskomplexitet på O(1). Dictionary är unik så inga duplicering. snabba get och set kan göras med Dictionary");
    }

    static void FindProduct()
    {
        // TODO:
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.
        string productCode = "";
        Console.Write("Ange produktkod: ");
        productCode = Console.ReadLine() ?? string.Empty;

        if (products.TryGetValue(productCode.ToUpper(), out var product))
        {
            Console.WriteLine($"Product {product}");
        }
        else
        {
            Console.WriteLine($"Produkten {productCode} saknas");
        }

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: Man vet inte om den angivna produktkod finns eller inte, så för att undvika krascher använder vi TryGetValue.");
    }

    static void AddProduct()
    {
        // TODO:
        // Läs in produktkod.
        // Gör produktkoden till stora bokstäver med .ToUpper().
        // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
        // Läs in namn.
        // Läs in pris (använd InputHelpers.ReadDecimal).
        // Läs in lagersaldo (använd InputHelpers.ReadInt).
        // Skapa ett Product-objekt.
        // Lägg till produkten i products-dictionaryn.
        // Lägg till ett loggmeddelande i logMessages.
        string productCode = "";
        string productName = "";
        decimal productPrice = 0;
        int productStock = 0;

        Console.WriteLine("Ange produktkoden du vill lägga till");
        productCode = (Console.ReadLine() ?? string.Empty).ToUpper();

        if (products.ContainsKey(productCode))
        {
            Console.WriteLine("Produkten finns redan");
        }
        else
        {
            productName = InputHelpers.ReadString("Ange produkt namn: ");
            productPrice = InputHelpers.ReadDecimal("Ange produkt pris: ");
            productStock = InputHelpers.ReadInt("Ange antal produkt i lager: ");

            products[productCode.ToUpper()] = new Product(productCode, productName, productPrice, productStock);
            logMessages.Add($"Lade till produkten {productCode}");
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: Nyckeln är den unika identifieraren och värdet är datan");
    }

    static void ChangeStock()
    {
        // TODO:
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Läs in nytt lagersaldo från användaren.
        // Validera
        // Ändra produktens Stock. Validera även i product
        // 
        // Logga ändringen.
        string productCode = "";
        int productStock = 0;

        productCode = InputHelpers.ReadString("Ange produktens produktkoden du vill fylla på: ").ToUpper();
        if (!products.TryGetValue(productCode, out var product))
        {
            Console.WriteLine($"Produkten {productCode} saknas");
            return;
        }

        do
        {
            productStock = InputHelpers.ReadInt("Ange hur mycket det finns i lagger: ");
            if (productStock < 0)
            {
                Console.WriteLine("Lagger kan inte vara negativt");
            }
        }
        while (productStock < 0);

        product.Stock = productStock;
        logMessages.Add($"ändrade lagger saldo för {productCode}");
    }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
        // TODO:
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?
        var itemPrice = new Dictionary<string, decimal>()
        {
            ["KAF"] = 15m,
            ["KAF"] = 12m,
            ["KAF"] = 18m,
            ["KAF"] = 35m,
        };

        if (itemPrice.TryGetValue(code.ToUpper(), out decimal price))
        {
            return price;
        }

        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: if else är hårdkodat. Dictionary vi kan använda .add och .remove för att ändra listan");

        return -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        // TODO:
        // Läs in kundens namn (använd InputHelpers.ReadString).
        // Skapa ett Customer-objekt med namnet.
        // Lägg kunden i customerQueue med Enqueue.
        // Skriv ut att kunden lagts till och vilken plats i kön de har.
        // Lägg till ett loggmeddelande i logMessages.
        string customerName = InputHelpers.ReadString("Ange ditt namn: ");
        Customer newCustomer = new Customer(customerName);
        customerQueue.Enqueue(newCustomer);

        Console.WriteLine($"{newCustomer.Name} har lagts till i kön, du är på plats {customerQueue.Count}");
        logMessages.Add($"La till kunden {newCustomer.Name} i kön");

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: First in first out");
    }

    static void ServeNextCustomer()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.

        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.

        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.
        if (customerQueue.Count != 0)
        {
            Customer currentCustomer = customerQueue.Dequeue();
            Console.WriteLine($"Serverar {currentCustomer.Name}");
            logMessages.Add($"Serverar kunden {currentCustomer.Name}");
        }
        else
        {
            Console.WriteLine("Kön är tom");
        }

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: För en Queue är FIFO medans en Stack är FILO");
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");

        // TODO:
        // Om customerQueue är tom, skriv att kön är tom.
        // Annars: loopa igenom customerQueue med en räknare.
        // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
        //
        // Exempel:
        // 1. Kalle (2026-05-26 10:01)
        // 2. Greta (2026-05-26 10:02)
        // 3. Stina (2026-05-26 10:03)
        //
        // Tips: foreach fungerar på Queue utan att ta bort elementen.
        int index = 1;
        if (customerQueue.Count != 0)
        {
            foreach (var customer in customerQueue)
            {
                Console.WriteLine($"{index}. {customer}");
                index++;
            }
        }
        else
        {
            Console.WriteLine("Kön är tom");
        }
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        // TODO:
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
        // Läs in produktkod.
        // Slå upp produkten med TryGetValue.
        // Kontrollera att produkten finns i lager (Stock > 0).
        // Minska produktens Stock med 1.
        // Skapa ett Sale-objekt med produktinfo och kundens namn.
        // Lägg Sale-objektet på saleHistory med Push.
        // Lägg till ett loggmeddelande i logMessages.
        //
        // Extra:
        // Bestäm om kunden ska tas bort från kön efter köp eller inte.
        // Motivera ditt val i kommentar.

        // Eftersome ServeNextCustomer redan Dequeue så behöver inte SellProduct göra det och om kunden vill köpa mer än ett produkt så kan vi använda SellProduct igen.

        Customer nextCustomer;
        string produktkod = "";
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Kön är tom");
            return;
        }
        nextCustomer = customerQueue.Peek();
        produktkod = InputHelpers.ReadString("Ange produktkoden: ").ToUpper();

        if (products.TryGetValue(produktkod, out var product))
        {
            if (product.Stock > 0)
            {
                product.Stock--;
                Sale newSale = new Sale(produktkod, product.Name, product.Price, nextCustomer.Name);
                saleHistory.Push(newSale);
                logMessages.Add($"La till försäljning av {product.Name} för {nextCustomer.Name} i försäljningshistorik");
            }
        }

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: enkelt att tabort om man gör fel för den ligger längst up på stacken");
    }

    static void UndoLastSale()
    {
        // TODO:
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.
        Sale undoSale;
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Försäljningshistorik är tom");
            return;
        }

        undoSale = saleHistory.Pop();
        if (products.TryGetValue(undoSale.ProductCode, out var product))
        {
            product.Stock++;

        }

        logMessages.Add($"Köpet för {undoSale.ProductName} har tagits bort för kunden {undoSale.CustomerName}");

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: Last In First Out");
    }

    static void ReverseTextLab()
    {
        // TODO:
        // Läs in en text från användaren.
        // Skriv ut texten bakofram använd en lämplig collektion.
        Stack<char> letters = new Stack<char>();
        Console.WriteLine("=== Stack-labb: vänd text ===");
        string text = InputHelpers.ReadString("Ange en text som du vill vända om: ");

        foreach (var letter in text) 
        { 
            letters.Push(letter); 
        }

        while(letters.Count > 0) 
        { 
            Console.Write(letters.Pop()); 
        }
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        // TODO:
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        
        if (logMessages.Count == 0)
        {
            Console.WriteLine("Meddelandeloggen är tom");
            return;
        }

        foreach (var log in logMessages)
        {
            Console.WriteLine(log);
        }

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: List är bra för a man vill kunna läsa allt utan att tabort nogoting");
    }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        // TODO:
        // Lägg till minst 4 egna varor med en loop.
        // Skriv ut hela listan.
        int counter = 0;
        foreach (var product in products)
        {
            shoppingList.Add(product.Value.Name);
            counter++;
            if (counter == 4) { break; }
        }

        foreach (var shopping in shoppingList)
        {
            Console.WriteLine(shopping);
        }

        // Fråga 1:
        // Vad betyder Count?
        Console.WriteLine("Svar 1: antal element");

        // Fråga 2:
        // Vad betyder Capacity?
        Console.WriteLine("Svar 2: antal element som får plats just nu innan den dubleras");

        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine("Svar 4: För öka med bara 1 varje gång costar för mycket tid medans dubblera är let för datorn att göra");
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

        // TODO:
        // Skriv ut alla veckodagar med en for-loop.
        // Tips: använd weekdays.Length för att veta hur många element det finns.
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }

        // TODO:
        // Skriv ut alla veckodagar med foreach.
        foreach (string weekday in weekdays) 
        {
            Console.WriteLine(weekdays);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: När man vet hur många element som ska ha");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: Out of bound error");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: För man kan inte ändra på den");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: För Dictionary sparar varje ord engång bara");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();
        string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in words)
        {
            string currentWord = word.ToLower();
            if (wordCounts.ContainsKey(currentWord))
            {
                wordCounts[currentWord]++;
            }
            else
            {
                wordCounts.Add(currentWord, 1);
            }
        }

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: Nyckeln = word, wordCounts how many count of the same word in the text");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }


    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        Stack<char> charStack = new Stack<char>();
        Dictionary<char, char> parenthesesDictionary = new Dictionary<char, char>();
        parenthesesDictionary.Add(')', '(');
        parenthesesDictionary.Add(']', '[');
        parenthesesDictionary.Add('}', '{');
        parenthesesDictionary.Add('>', '<');

        foreach (char c in text)
        {
            // check if we have a valid open tag if so add it to the stack.
            if (parenthesesDictionary.ContainsValue(c))
            {
                charStack.Push(c);
            }
            // check if we have a valid closing tag.
            // see if the stack is empty if so return false.
            // see if the last added open tag is matching the closing tag if not return false
            // if the closing tag is a mtach to the opening tag we remove it from the stack
            else if (parenthesesDictionary.ContainsKey(c))  
            {
                if (charStack.Count == 0 || parenthesesDictionary[c] != charStack.Peek())
                {
                    return false;
                }
                charStack.Pop();
            }
        }

        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: TODO");

        return charStack.Count == 0;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: För int är value type så number 1 och 2 får sin egen kopia");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: För att Points är int och inte static så den har sin egen kopia");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: Efersom product2 pointar på sama object så ändras det på båda");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: Product är en reference type");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: Objecten new new Product(\"KAF\", \"Kaffe\", 15, 20) ligger på heapen med pointers som pointar på den");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: Att 2 variable refererar sama adress");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: stacken i minnet tillhör datorn. Medans Stack<T> är en datatyp som man kan manipulerar");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
}
