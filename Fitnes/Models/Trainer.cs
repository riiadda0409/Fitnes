namespace Fitnes.Models;

public class Trainer : ObservableObject
{
    private string _id = Guid.NewGuid().ToString();
    private string _fullName = string.Empty;
    private string _specialization = string.Empty;
    private decimal _personalTrainingPrice;

    public string Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Specialization
    {
        get => _specialization;
        set => SetProperty(ref _specialization, value);
    }

    public decimal PersonalTrainingPrice
    {
        get => _personalTrainingPrice;
        set => SetProperty(ref _personalTrainingPrice, value);
    }

    public override string ToString() => FullName;
}
