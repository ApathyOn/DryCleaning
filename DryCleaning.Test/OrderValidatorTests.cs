
using DryCleaning.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DryCleaning.Tests;

[TestClass]
public class OrderValidatorTests
{
    private OrderValidator validator = null!;

    public TestContext TestContext { get; set; } = null!;

    [TestInitialize]
    public void Setup()
    {
        validator = new OrderValidator();
    }

    private void PrintTestResult(
        string testName,
        string input,
        bool expected,
        bool actual,
        string expectedError,
        string actualError)
    {
        TestContext.WriteLine("----------------------------------------");
        TestContext.WriteLine($"ТЕСТ: {testName}");
        TestContext.WriteLine($"Входные данные: {input}");
        TestContext.WriteLine($"Ожидаемый результат: {expected}");
        TestContext.WriteLine($"Фактический результат: {actual}");
        TestContext.WriteLine($"Ожидаемая ошибка: {expectedError}");
        TestContext.WriteLine($"Фактическая ошибка: {actualError}");
        TestContext.WriteLine("СТАТУС: ПРОВЕРКИ ВЫПОЛНЕНЫ");
        TestContext.WriteLine("----------------------------------------");
    }

    [TestMethod]
    public void ValidOrder_ReturnsTrue()
    {
        bool result = validator.TryValidate(
            "Иванов Иван Иванович",
            "Мужское пальто",
            "Химчистка",
            1500,
            out string error
        );

        PrintTestResult(
            "Проверка корректной заявки",
            "Иванов Иван Иванович; Мужское пальто; Химчистка; 1500",
            true, result, "", error
        );

        Assert.IsTrue(result);
        Assert.AreEqual(string.Empty, error);
    }

    [TestMethod]
    public void EmptyOwnerName_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "",
            "Мужское пальто",
            "Химчистка",
            1500,
            out string error
        );

        PrintTestResult(
            "Проверка пустого ФИО",
            "Пустое ФИО; Мужское пальто; Химчистка; 1500",
            false, result, "Введите ФИО владельца.", error
        );

        Assert.IsFalse(result);
        Assert.AreEqual("Введите ФИО владельца.", error);
    }

    [TestMethod]
    public void EmptyItemDescription_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "Иванов Иван Иванович",
            "",
            "Химчистка",
            1500,
            out string error
        );

        PrintTestResult(
            "Проверка пустого описания изделия",
            "Иванов Иван Иванович; Пустое описание; Химчистка; 1500",
            false, result, "Введите описание изделия.", error
        );

        Assert.IsFalse(result);
        Assert.AreEqual("Введите описание изделия.", error);
    }

    [TestMethod]
    public void EmptyServiceType_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "Иванов Иван Иванович",
            "Мужское пальто",
            "",
            1500,
            out string error
        );

        PrintTestResult(
            "Проверка отсутствия вида услуги",
            "Иванов Иван Иванович; Мужское пальто; Пустая услуга; 1500",
            false, result, "Выберите вид услуги.", error
        );

        Assert.IsFalse(result);
        Assert.AreEqual("Выберите вид услуги.", error);
    }

    [TestMethod]
    public void NegativeCost_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "Иванов Иван Иванович",
            "Мужское пальто",
            "Химчистка",
            -500,
            out string error
        );

        PrintTestResult(
            "Проверка отрицательной стоимости",
            "Иванов Иван Иванович; Мужское пальто; Химчистка; -500",
            false, result, "Заявка должна быть отклонена.", error
        );

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ZeroCost_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "Иванов Иван Иванович",
            "Мужское пальто",
            "Химчистка",
            0,
            out string error
        );

        PrintTestResult(
            "Проверка нулевой стоимости",
            "Иванов Иван Иванович; Мужское пальто; Химчистка; 0",
            false, result, "Заявка должна быть отклонена.", error
        );

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void WhitespaceOwnerName_ReturnsFalse()
    {
        bool result = validator.TryValidate(
            "   ",
            "Мужское пальто",
            "Химчистка",
            1500,
            out string error
        );

        PrintTestResult(
            "Проверка ФИО из пробелов",
            "ФИО: три пробела; Мужское пальто; Химчистка; 1500",
            false, result, "Заявка должна быть отклонена.", error
        );

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void PositiveCost_ReturnsTrue()
    {
        bool result = validator.TryValidate(
            "Петров Пётр Петрович",
            "Женское платье",
            "Стирка",
            0.01m,
            out string error
        );

        PrintTestResult(
            "Проверка минимальной положительной стоимости",
            "Петров Пётр Петрович; Женское платье; Стирка; 0.01",
            true, result, "", error
        );

        Assert.IsTrue(result);
    }
}
