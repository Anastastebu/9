using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

// Простір імен проекту (має збігатися у всіх файлах проекту, наприклад Program.cs)
namespace WindowsFormsApplication1
{
    // Головний клас форми, який успадковується від стандартного класу Form
    public partial class Form1 : Form
    {
        // Конструктор форми (запускається при старті програми)
        public Form1()
        {
            InitializeComponent(); // Метод, що малює кнопки, вікна та налаштування з дизайнера
        }

        // Структура (маленький контейнер даних) для опису префікса транзистора
        public struct transPrefixName
        {
            public string PrefixName; // Саме ім'я префікса (наприклад, "AC", "BC")
            public string PrefixText; // Опис, що цей префікс означає (наприклад, "Germanium...")
        }

        // Основний клас, що описує транзистор і колекцію транзисторів
        public class CaseTransistors
        {
            // --- Властивості (Properties) ---
            // get; set; дозволяє автоматично читати та записувати дані в ці змінні
            public string transType { get; set; }       // Тип транзистора (напр. "Bipolar")
            public string transName { get; set; }       // Назва транзистора (напр. "AC126")
            public string transModelName { get; set; }  // Назва математичної моделі

            // --- Поля класу ---
            transPrefixName[] Prefixs;       // Масив, де ми будемо зберігати довідник правильних префіксів
            CaseTransistors[] transistors;   // Масив об'єктів цього ж класу (вкладені транзистори)
            public int Length;               // Змінна для зберігання розміру масиву
            public int ErrorKod;             // Код помилки: 0-ОК, 1-Вихід за межі масиву, 2-Невірний префікс

            // --- Конструктор класу ---
            // Спрацьовує, коли ми пишемо "new CaseTransistors(...)"
            public CaseTransistors(int size, string type, string tname, string modelName)
            {
                transistors = new CaseTransistors[size]; // Виділяємо пам'ять під масив транзисторів розміром 'size'
                Length = size;                           // Запам'ятовуємо цей розмір
                setPrefixName();                         // Викликаємо метод, який заповнить довідник префіксів

                // Записуємо дані самого "контейнера" або поточного транзистора
                transType = type;
                transName = tname;
                transModelName = modelName;
            }

            // --- Перевизначення методу ToString ---
            // Це вказує програмі, як перетворити об'єкт транзистора в рядок тексту
            public override string ToString()
            {
                return " Транзистор " + transName + " Тип " + transType + " модель " + transModelName;
            }

            // --- Метод заповнення довідника префіксів ---
            void setPrefixName()
            {
                Prefixs = new transPrefixName[14]; // Створюємо масив на 14 елементів

                // Вручну заповнюємо кожен елемент масиву даними про префікси
                Prefixs[0].PrefixName = "AC"; Prefixs[0].PrefixText = "Germanium small-signal AF transistor";
                Prefixs[1].PrefixName = "AD"; Prefixs[1].PrefixText = "Germanium AF power transistor";
                Prefixs[2].PrefixName = "AF"; Prefixs[2].PrefixText = "Germanium small-signal RF transistor";
                Prefixs[3].PrefixName = "AL"; Prefixs[3].PrefixText = "Germanium RF power transistor";
                Prefixs[4].PrefixName = "AS"; Prefixs[4].PrefixText = "Germanium switching transistor";
                Prefixs[5].PrefixName = "AU"; Prefixs[5].PrefixText = "Germanium power switching transistor";
                Prefixs[6].PrefixName = "BC"; Prefixs[6].PrefixText = "Silicon, small signal transistor";
                Prefixs[7].PrefixName = "BD"; Prefixs[7].PrefixText = "Silicon, power transistor";
                Prefixs[8].PrefixName = "BF"; Prefixs[8].PrefixText = "Silicon, RF (high frequency)";
                Prefixs[9].PrefixName = "BS"; Prefixs[9].PrefixText = "Silicon, switching transistor";
                Prefixs[10].PrefixName = "BL"; Prefixs[10].PrefixText = "Silicon, high frequency, high power";
                Prefixs[11].PrefixName = "BU"; Prefixs[11].PrefixText = "Silicon, high voltage";
                Prefixs[12].PrefixName = "CF"; Prefixs[12].PrefixText = "Gallium Arsenide small-signal";
                Prefixs[13].PrefixName = "CL"; Prefixs[13].PrefixText = "Gallium Arsenide Microwave power";
            }

            // --- Метод перевірки префікса ---
            // Приймає рядок (напр. "AC") і шукає його в масиві Prefixs
            bool OkPrefixName(string prefix)
            {
                for (int i = 0; i < 14; i++) // Проходимо циклом по всіх 14 елементах
                {
                    if (Prefixs[i].PrefixName == prefix) return true; // Якщо знайшли збіг — повертаємо true (правда)
                }
                return false; // Якщо цикл закінчився і нічого не знайшли — повертаємо false (брехня)
            }

            // --- Метод перевірки індексу ---
            // Перевіряє, чи не намагаємося ми звернутися до неіснуючого елемента масиву
            bool OkIndex(int i)
            {
                // Індекс має бути >= 0  ТА менше за довжину масиву
                if (i >= 0 && i < Length) return true;
                else return false;
            }

            // --- ІНДЕКСАТОР (Головна частина лабораторної) ---
            // Дозволяє звертатися до об'єкта як до масиву: obj[0], obj[1]...
            public CaseTransistors this[int index]
            {
                // Блок GET: спрацьовує, коли ми ЧИТАЄМО значення (var t = MyTr[0])
                get
                {
                    if (OkIndex(index)) // Перевіряємо, чи індекс коректний
                    {
                        ErrorKod = 0; // Помилок немає
                        return transistors[index]; // Повертаємо транзистор з масиву
                    }
                    else
                    {
                        ErrorKod = 1; // Записуємо код помилки 1 (невірний індекс)
                        return null;  // Повертаємо "нічого"
                    }
                }
                // Блок SET: спрацьовує, коли ми ЗАПИСУЄМО значення (MyTr[0] = t)
                set
                {
                    // 1. Спочатку перевіряємо, чи індекс в межах масиву
                    if (!OkIndex(index))
                    {
                        ErrorKod = 1; // Код помилки 1
                        return;       // Виходимо з методу, нічого не записуючи
                    }

                    // 2. Перевіряємо префікс імені транзистора
                    string currentPrefix = "";
                    // Перевіряємо довжину імені, щоб не виникла помилка, якщо ім'я коротше 2 букв
                    if (value.transName.Length >= 2)
                        currentPrefix = value.transName.Substring(0, 2); // Беремо перші 2 букви (напр. з "AC126" беремо "AC")

                    // Якщо префікса немає в нашому списку дозволених
                    if (!OkPrefixName(currentPrefix))
                    {
                        ErrorKod = 2; // Код помилки 2 (невірний префікс)
                        return;       // Виходимо, не записуючи транзистор
                    }

                    // 3. Якщо всі перевірки пройшли успішно
                    transistors[index] = value; // Записуємо транзистор у масив
                    ErrorKod = 0;               // Скидаємо код помилки в 0
                }
            }
        }

        // --- Обробник натискання кнопки ---
        private void button1_Click(object sender, EventArgs e)
        {
            // Створюємо "колекцію" MyTr, яка може зберігати 5 транзисторів
            CaseTransistors MyTr = new CaseTransistors(5, "Bipolar", "AC126", "EbbersMoll");

            // Створюємо окремі об'єкти транзисторів для тестування
            CaseTransistors MyTr1 = new CaseTransistors(1, "Field-effet", "AC126", "Gummel-Poon");
            CaseTransistors MyTr2 = new CaseTransistors(1, "Field-effet", "AD133", "Gummel-Poon");
            CaseTransistors MyTr3 = new CaseTransistors(1, "Schottky", "BD139", "Gummel-Poon");

            // Цей транзистор має назву "00117". "00" немає в списку префіксів -> буде помилка
            CaseTransistors MyTr4 = new CaseTransistors(1, "Avalanche", "00117", "EbbersMoll");

            CaseTransistors MyTr5 = new CaseTransistors(1, "Darlington", "BLW34", "EbbersMoll");

            // Ці транзистори пізніше спробуємо записати на 6-ту та 7-му позиції (індекси 5 і 6),
            // але масив має розмір 5 (індекси 0-4) -> буде помилка
            CaseTransistors MyTr6 = new CaseTransistors(1, "Photo", "BU508", "EbbersMoll");
            CaseTransistors MyTr7 = new CaseTransistors(1, "Bipolar", "CLY10", "EbbersMoll");

            string sMessage = ""; // Змінна для формування тексту звіту

            // --- Блок додавання транзисторів ---

            // Спроба додати MyTr1 на позицію 0
            MyTr[0] = MyTr1; // Тут спрацьовує індексатор SET
            // Перевіряємо, чи виникла помилка під час запису
            if (MyTr.ErrorKod > 0)
                sMessage += "\n 1 Транзистор не додано " + MyTr1.transName + " код помилки " + MyTr.ErrorKod;
            else
                sMessage += "\n 1 Транзистор додано " + MyTr1.transName;

            // Спроба додати MyTr2 на позицію 1
            MyTr[1] = MyTr2;
            if (MyTr.ErrorKod > 0) sMessage += "\n 2 Транзистор не додано " + MyTr2.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 2 Транзистор додано " + MyTr2.transName;

            // Спроба додати MyTr3 на позицію 2
            MyTr[2] = MyTr3;
            if (MyTr.ErrorKod > 0) sMessage += "\n 3 Транзистор не додано " + MyTr3.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 3 Транзистор додано " + MyTr3.transName;

            // Спроба додати MyTr4 на позицію 3. 
            // MyTr4 має ім'я "00117", префікс "00" невалідний -> ErrorKod стане 2
            MyTr[3] = MyTr4;
            if (MyTr.ErrorKod > 0) sMessage += "\n 4 Транзистор не додано " + MyTr4.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 4 Транзистор додано " + MyTr4.transName;

            // Спроба додати MyTr5 на позицію 4 -> Успіх
            MyTr[4] = MyTr5;
            if (MyTr.ErrorKod > 0) sMessage += "\n 5 Транзистор не додано " + MyTr5.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 5 Транзистор додано " + MyTr5.transName;

            // Спроба додати MyTr6 на позицію 5. 
            // Масив має довжину 5 (індекси 0,1,2,3,4). Індекс 5 не існує -> ErrorKod стане 1
            MyTr[5] = MyTr6;
            if (MyTr.ErrorKod > 0) sMessage += "\n 6 Транзистор не додано " + MyTr6.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 6 Транзистор додано " + MyTr6.transName;

            // Спроба додати MyTr7 на позицію 6 -> Помилка індексу (ErrorKod 1)
            MyTr[6] = MyTr7;
            if (MyTr.ErrorKod > 0) sMessage += "\n 7 Транзистор не додано " + MyTr7.transName + " код помилки " + MyTr.ErrorKod;
            else sMessage += "\n 7 Транзистор додано " + MyTr7.transName;

            // Виводимо накопичений звіт у ліве вікно (label1)
            label1.Text = sMessage;

            // --- Формування другого звіту (список успішних) ---
            sMessage = "";
            for (int i = 0; i < MyTr.Length; i++)
            {
                // Тут спрацьовує індексатор GET (MyTr[i])
                // Якщо комірка не пуста (там є транзистор)
                if (MyTr[i] != null)
                    sMessage += "\n " + MyTr[i].ToString(); // Додаємо опис транзистора в рядок
            }
            // Виводимо список транзисторів у праве вікно (label2)
            label2.Text = sMessage;
        }
    }
}