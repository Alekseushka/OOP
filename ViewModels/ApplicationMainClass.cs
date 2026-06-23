using NewGraphicEditor.Data;
using NewGraphicEditor.Models;
using NewGraphicEditor.Models.ModelsShapes;
using NewGraphicEditor.Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
namespace NewGraphicEditor.ViewModels
   
{
    public class ApplicationMainClass : INotifyPropertyChanged
    {
        // Реализация интерфейса INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        // Определение фигур
        private Shapes _shape;
        public Shapes Shape
        {
            get => _shape;
            set
            {
                 _shape = value;
                 _currentPointIndex = 0; //индекс для отрисовки
                 OnPropertyChanged(nameof(Shape));
                
            }
        }
        public ShapesCollection<Shapes> CollectionShapes { get; set; }  // Список для хранения объектов

        // Поля для координат
        private int _inputX;
        public int InputX
        {
            get => _inputX;
            set
            {
                _inputX = value;
                OnPropertyChanged(nameof(InputX));
            }
        }

        private int _inputY;
        public int InputY
        {
            get => _inputY;
            set
            {
                _inputY = value;
                OnPropertyChanged(nameof(InputY));
            }
        }

        // Команда для добавления точки
        private ApplicationCommands _addPointCommand;
        private int _currentPointIndex = 0;

        public ApplicationCommands AddPointCommand
        {
            get
            {
                return _addPointCommand ?? (_addPointCommand = new ApplicationCommands(obj =>
                {
                    var canvas = obj as Canvas;

                    if (canvas != null && Shape != null)
                    {
                        ProcessShape(canvas, Shape);
                    }
                }));
            }
        }

        //реализация третьей таски (сериализация коллекции, добавление нового элемента, удаление элементов из коллекции)

        private ApplicationCommands _serializerCollection;

        private FileSystem _fileSystem = new FileSystem();
        private string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "MyCollectionShapes.xml");
        
        public ApplicationCommands SerializerCollection
        {
            get
            {
                return _serializerCollection ?? (_serializerCollection = new ApplicationCommands(obj =>
                {
                    _fileSystem.SaveToFile(_filePath, CollectionShapes.ListShapes.ToList());
                    MessageBox.Show("Коллекция сохранена");
                }));
            }
        }

        private ApplicationCommands _addNewShape;
        public ApplicationCommands AddNewShape
        {
            get
            {
                return _addNewShape ?? (_addNewShape = new ApplicationCommands(obj =>
                {
                    var ellipse = new Ellipses
                    {
                        NameShape = "Круг",
                    };

                    CollectionShapes.Add(ellipse);
                    Shape = ellipse;

                    MessageBox.Show("Круг добавлен");
                }));
            }
        }

        private ApplicationCommands _deleteShape;
        public ApplicationCommands DeleteShape
        {
            get
            {
                return _deleteShape ?? (_deleteShape = new ApplicationCommands(obj =>
                {
                    Shapes shape = obj as Shapes;

                    if (shape == null)
                        shape = Shape;

                    if (shape != null)
                    {
                        CollectionShapes.RemoveNewShape(shape);

                        if (Shape == shape)
                            Shape = null;

                        MessageBox.Show("Фигура удалена");
                    }
                },
                obj => CollectionShapes != null && CollectionShapes.ListShapes != null && CollectionShapes.ListShapes.Count > 0));
            }
        }
        // Метод для обработки добавления точек
        private void ProcessShape(Canvas canvas, Shapes shape)
        {
            int pointsNeeded = 0;

            if (shape is Lines)
                pointsNeeded = 4; 
            if(shape is Triangle)
                pointsNeeded = 6;
            if (shape is Ellipses)
                pointsNeeded = 6;
            if(shape is Rectangles)
                pointsNeeded = 8;
            if (shape is ClientModel)
                pointsNeeded =6;

            //вынести это нужно(но сейчас лень, так что будет пока что так)
            string pathLibrary = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TrapeziumLibrary.dll");
            Assembly asm = Assembly.LoadFrom(pathLibrary);
            Type type = asm.GetType("TrapeziumLibrary.Trapezium");
            if (type != null)
            {
                if (shape.GetType().Name == "Trapezium" || shape.GetType().FullName == "TrapeziumLibrary.Trapezium")
                {
                    pointsNeeded = 8;
                }


            }

            if (_currentPointIndex < shape.point.Length)
            {
                shape.point[_currentPointIndex] = InputX;
                shape.point[_currentPointIndex + 1] = InputY;
                _currentPointIndex += 2;

                //Для обновлдения информации о текущем состоянии
                shape.Info = $"Добавлена точка ({InputX}, {InputY}). Осталось точек: {(pointsNeeded - _currentPointIndex) / 2}";

                if (_currentPointIndex >= pointsNeeded)
                {
                    var drawer = DrawerFactory.GetDrawer(shape);
                    if (drawer == null)
                    {
                        shape.Info = "Ошибка: не найден класс для отрисовки фигуры";
                        return;
                    }

                    drawer.Draw(canvas, shape);

                    _currentPointIndex = 0;
                    shape.Info = "Фигура нарисована!/Или возникла ошибка!";
                    InputX = 0;
                    InputY = 0;
                }
            }
            else
            {
                shape.Info = "Ошибка: превышен лимит точек для фигуры";
            }
        }


        public ApplicationMainClass()
        {
            CollectionShapes = new ShapesCollection<Shapes>()
            {
                new Lines() { NameShape = "Отрезок" },
                new Triangle() {NameShape = "Треугольник" },
                new Ellipses() {NameShape = "Эллипс" },
                new Rectangles() {NameShape = "Прямоугольник" }
            };
           
            //реализация 4-ой таски
            string pathLibrary = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TrapeziumLibrary.dll");
            try
            {
                Assembly asm = Assembly.LoadFrom(pathLibrary);
                Type type = asm.GetType("TrapeziumLibrary.Trapezium");
                if (type != null)
                {
                    var Trapezium = (Shapes)Activator.CreateInstance(type);
                    Trapezium.NameShape = "Трапеция";
                    CollectionShapes.Add(Trapezium);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            //реализация 5-ой таски
            //+1 для трапеции
            List<string> resultEncryption = new List<string>();
            foreach (var shape in CollectionShapes)
            {
                var encryption = new Encryption(shape.NameShape);
                var resultString = encryption.Vigener(true);//шифрование
                resultEncryption.Add(resultString);
            }

            string pathTXTFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "EncryplionModels.txt");
            using (StreamWriter writer = new StreamWriter(pathTXTFile, true))
            {
                foreach (var elements in resultEncryption)
                {
                    writer.WriteLine(elements);
                }

            }
            //реализация 6-ой таски
            //string sourceDll = @"C:\Users\Константин\Downloads\EncryptionPlugin\EncryptionPlugin\bin\Debug\EncryptionPlugin.dll";
            //string destDll = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EncryptionPlugin.dll");

            //try
            //{
            //    if (!File.Exists(destDll))
            //    {
            //        File.Copy(sourceDll, destDll, true);
            //    }

            //    byte[] asmBytes = File.ReadAllBytes(destDll);
            //    Assembly asm = Assembly.Load(asmBytes);

            //    Type type = asm.GetType("EncryptionPlugin.CaesarPlugin");

            //    if (type == null)
            //    {
            //        throw new Exception("Тип EncryptionPlugin.CaesarPlugin не найден в DLL");
            //    }

            //    object pluginInstance = Activator.CreateInstance(type);

            //    MethodInfo processMethod = type.GetMethod("ProcessBeforeSave");

            //    if (processMethod == null)
            //    {
            //        throw new Exception("Метод ProcessBeforeSave не найден");
            //    }

            //    List<string> newResultEncryption = new List<string>();

            //    foreach (var shape in CollectionShapes)
            //    {
            //        string encryptedText = (string)processMethod.Invoke(pluginInstance, new object[] { shape.NameShape });
            //        newResultEncryption.Add(encryptedText);
            //    }

            //    string pathNewTXT = @"C:\Users\Константин\Desktop\ООП\GraphicEditor\ApplicationGraphicEditor\Data\SixthTask.txt";

            //    using (StreamWriter writer = new StreamWriter(pathNewTXT, true, Encoding.UTF8))
            //    {
            //        foreach (var elements in newResultEncryption)
            //        {
            //            writer.WriteLine(elements);
            //        }
            //    }
            //    foreach (var t in asm.GetTypes())
            //    {
            //        MessageBox.Show(t.FullName);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
            //сериализация
            _fileSystem.SaveToFile(_filePath, CollectionShapes.ListShapes.ToList());
            MessageBox.Show("Коллекция сохранена");
        }
    }
}