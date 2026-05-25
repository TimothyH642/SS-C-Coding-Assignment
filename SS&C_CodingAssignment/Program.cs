TxtFileOpener txtFileOpener = new TxtFileOpener();
StringFilters stringFilters = new StringFilters();

string fileContents = txtFileOpener.OpenFile();

Console.WriteLine("\n\nAll Filters:\n" + stringFilters.FilterAll(fileContents));
Console.ReadLine();
