List<IStringFilter> filters = new()
{
    new LessThanThreeFilter(),
    new CharTFilter(),
    new MiddleVowelFilter()
};

TxtFileOpener txtFileOpener = new TxtFileOpener();
StringFilterPipeline pipeline = new StringFilterPipeline(filters);

string fileContents = txtFileOpener.OpenFile();

string result = pipeline.Filter(fileContents);

Console.WriteLine("All Filters:\n");
Console.WriteLine(result);

Console.ReadLine();
