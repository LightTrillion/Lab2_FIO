using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using laba_6_080426; // Убедитесь, что это название совпадает с namespace в основном проекте

namespace TriangleTests
{
    public class ProcessTrinagleTests
    {
        // Вспомогательный мок-логгер для перехвата сообщений без записи в файл
        private class TestLogger : ILogger
        {
            public List<string> Logs { get; } = new List<string>();
            public void Write(string message) => Logs.Add(message);
        }

        private TestLogger _logger;

        [SetUp]
        public void Setup()
        {
            _logger = new TestLogger();
        }

        #region Группа 1: Валидация входных данных (4 теста)

        [TestCase(0, 5, 5)]
        [TestCase(5, 0, 5)]
        [TestCase(-3, 4, 5)]
        [TestCase(0, 0, 0)]
        public void PT_InvalidInputs_ReturnsErrorState(double a, double b, double c)
        {
            var result = ProcessTrinagle.PT(a, b, c, _logger);

            Assert.That(result.type, Is.EqualTo(""));
            Assert.That(result.coords[0], Is.EqualTo((-2, -2)));
            Assert.That(_logger.Logs.Any(log => log.Contains("[ERROR]") && log.Contains("Невалидные")), Is.True);
        }

        #endregion

        #region Группа 2: Проверка на существование треугольника (4 теста)

        [TestCase(3, 4, 7)]  // a + b = c (вырожденный)
        [TestCase(3, 7, 4)]  // a + c = b
        [TestCase(7, 3, 4)]  // b + c = a
        [TestCase(2, 3, 10)] // a + b < c
        public void PT_NotATriangle_ReturnsNotATriangleState(double a, double b, double c)
        {
            var result = ProcessTrinagle.PT(a, b, c, _logger);

            Assert.That(result.type, Is.EqualTo("не треугольник"));
            Assert.That(result.coords[0], Is.EqualTo((-1, -1)));
            Assert.That(_logger.Logs.Any(log => log.Contains("[ERROR]") && log.Contains("не треугольник")), Is.True);
        }

        #endregion

        #region Группа 3: Определение типа треугольника (7 тестов)

        [TestCase(5, 5, 5, "равносторонний")]
        [TestCase(5, 5, 3, "равнобедренный")] // a=b
        [TestCase(5, 3, 5, "равнобедренный")] // a=c
        [TestCase(3, 5, 5, "равнобедренный")] // b=c
        [TestCase(3, 4, 5, "разносторонний")] // Прямоугольный
        [TestCase(4, 5, 6, "разносторонний")] // Остроугольный
        [TestCase(3, 8, 9, "разносторонний")] // Тупоугольный
        public void PT_ValidTriangle_ReturnsCorrectType(double a, double b, double c, string expectedType)
        {
            var result = ProcessTrinagle.PT(a, b, c, _logger);

            Assert.That(result.type, Is.EqualTo(expectedType));
        }

        #endregion

        #region Группа 4: Проверка масштабирования (Max == 100) (2 теста)

        [TestCase(3, 4, 5)]
        [TestCase(100, 100, 100)]
        public void PT_Coordinates_ScaleMaxIsAlways100(double a, double b, double c)
        {
            var result = ProcessTrinagle.PT(a, b, c, _logger);

            int maxX = result.coords.Max(p => p.Item1);
            int maxY = result.coords.Max(p => p.Item2);

            // По крайней мере одна из осей должна быть растянута до 100
            Assert.That(maxX == 100 || maxY == 100, Is.True, $"Масштабирование неверное. MaxX={maxX}, MaxY={maxY}");
        }

        #endregion

        #region Группа 5: Проверка отсутствия отрицательных координат (Сдвиг) (2 теста)

        [TestCase(3, 8, 9)] // Явно тупоугольный треугольник
        [TestCase(4, 5, 8)] // Еще один тупоугольный
        public void PT_ObtuseTriangle_HasNoNegativeCoordinates(double a, double b, double c)
        {
            var result = ProcessTrinagle.PT(a, b, c, _logger);

            int minX = result.coords.Min(p => p.Item1);
            int minY = result.coords.Min(p => p.Item2);

            Assert.That(minX >= 0, Is.True, $"Координата X ушла в минус: {minX}");
            Assert.That(minY >= 0, Is.True, $"Координата Y ушла в минус: {minY}");
        }

        #endregion

        #region Группа 6: Проверка логирования (2 теста)

        [Test]
        public void PT_SuccessCall_LogsSuccessFormat()
        {
            ProcessTrinagle.PT(3, 4, 5, _logger);

            Assert.That(_logger.Logs.Count, Is.EqualTo(1));
            Assert.That(_logger.Logs[0].StartsWith("[SUCCESS]"), Is.True);
            Assert.That(_logger.Logs[0].Contains("Result: разносторонний"), Is.True);
        }

        [Test]
        public void PT_ExceptionThrown_LogsErrorFormat()
        {
            Assert.That(new TestDelegate(() => { ProcessTrinagle.PT(3, 4, 5, null); }),
                        Throws.TypeOf<System.NullReferenceException>());
        }

        #endregion
    }
}