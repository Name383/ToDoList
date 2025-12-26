using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ToDoList
{
    public class ToDo : INotifyPropertyChanged
    {
        //флаг выполнения задачи
        private bool complete = false;

        //событие для уведомления об изменении свойств (для привязки данных)
        public event PropertyChangedEventHandler? PropertyChanged;
        
        //текст задачи
        public string Task { get; set; }
        
        ///конструктор задачи
        ///name="task"> nекст задачи
        ///name="complete"> c татус выполнения
        public ToDo(string task, bool complete) { Task = task; Complete = complete; }

        ///свойство выполнения задачи
        ///при изменении обновляет визуальное оформление (зачеркивание текста)
        public bool Complete
        {
            get => complete;
            set
            {
                if (complete != value)
                {
                    complete = value;
                    OnPropertyChanged();
                    //обновление декорации текста при изменении статуса
                    OnPropertyChanged(nameof(TextDecorations));
                }
            }
        }

        ///декорация текста (зачеркивание для выполненных)
        public TextDecorations TextDecorations => Complete ? TextDecorations.Strikethrough : TextDecorations.None;
        
        ///метод для уведомления об изменении свойства
        ///name="prop"> имя измененного свойства
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }

    ///ViewModel для главной страницы (в паттерне mvvm)
    public class ToDoViewModel : INotifyPropertyChanged
    {
        //текущий текст задачи из поля ввода
        private string task = "";
        //статус выполнения (для создания новой задачи)
        private bool complete = false;

        //событие для уведомления об изменении свойств
        public event PropertyChangedEventHandler? PropertyChanged;

        //команда для добавления новой зд
        public ICommand AddTask {  get; set; }
        //команда для удаления зд
        public ICommand RemoveTask { get; set; }
        //коллекция всех задач (для автоматического обновления уи)
        public ObservableCollection<ToDo> ToDoList { get; } = new();

        ///конструктор ViewModel
        ///инициализирует команды для работы с зд
        public ToDoViewModel()
        {
            //команда добавления зд(проверяет, что текст не пустой)
            AddTask = new Command<string>((task) =>
            {
                complete = false;
                if (!string.IsNullOrWhiteSpace(Task))
                {
                    //добавление новой зд в коллекцию
                    ToDoList.Add(new ToDo(Task, complete));
                    //очистка поля ввода после добавления
                    Task = "";
                }
            },
            //условие выполнения команды (текст не должен быть пустым)
            (task) => !string.IsNullOrWhiteSpace(task));

            //команда удаления зд из списка
            RemoveTask = new Command<ToDo>((ToDo todo) =>
            {
                ToDoList.Remove(todo);
            });
        }

        ///свойство для текста задачи из поля ввода
        public string Task
        {
            get => task;
            set
            {
                if (task != value)
                {
                    task = value;
                    OnPropertyChanged();
                }
            }
        }
        ///свойство статуса выполнения (используется при создании новой задачи)
        public bool Complete
        {
            get => complete;
            set
            {
                if (complete != value)
                {
                    complete = value;
                    OnPropertyChanged();
                }
            }
        }
        ///декорация текста для viewmodel (не используется напрямую сейчас)
        public TextDecorations TextDecorations => Complete ? TextDecorations.Strikethrough : TextDecorations.None;

        ///метод для уведомления об изменении свойства
        ///также обновляет возможность выполнения команды AddTask
        ///name="prop">имя измененного свойства
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
            //обновление состояния команды добавления зд
            ((Command)AddTask).ChangeCanExecute();
        }
    }
}
