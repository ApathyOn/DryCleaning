
using DryCleaning.Models;

namespace DryCleaning.Services;

public class ReceiptService
{
    public string CreateReceipt(Order order)
    {
        return $"""
            ========================================
                       КВИТАНЦИЯ
            ========================================

            Номер заказа: {order.Id}

            ФИО владельца:
            {order.OwnerName}

            Описание изделия:
            {order.ItemDescription}

            Вид услуги:
            {order.ServiceType}

            Дата приёма:
            {order.AcceptanceDate:dd.MM.yyyy}

            Стоимость услуги:
            {order.Cost:N2} руб.

            ========================================
                  Благодарим за обращение!
            ========================================
            """;
    }
}
