using GrokkingAlgorithms;
using GrokkingAlgorithms.Algorithms;

internal class Program
{
    private static void Main(string[] args)
    {
        var central = new ExercisesCenter(new Dictionary<string, Action>()
        {

            { $"{nameof(BinarySearch)}", BinarySearch.Execute },
        });

        central.SelecionarEExecutar();
    }
}