
namespace DryCleaning.Services;

public class OrderValidator
{
    public bool TryValidate(
        string ownerName,
        string itemDescription,
        string serviceType,
        decimal cost,
        out string error)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            error = "Введите ФИО владельца.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(itemDescription))
        {
            error = "Введите описание изделия.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(serviceType))
        {
            error = "Выберите вид услуги.";
            return false;
        }

        if (cost <= 0)
        {
            error = "Стоимость услуги должна быть больше нуля.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
