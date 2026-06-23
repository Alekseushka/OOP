using NewGraphicEditor.Data;
using NewGraphicEditor.Models;
using NewGraphicEditor.Models.ModelsShapes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Xml.Serialization;


namespace NewGraphicEditor.Service
{
    public interface IFileService
    {
        List<Shapes> OpenFile(string filePath);
        void SaveToFile(string filePath, List<Shapes> shapes);
    }

    public class FileSystem : IFileService
    {
        private static XmlSerializer CreateShapesSerializer()
        {
            var types = new List<Type>
            {
                typeof(Lines),
                typeof(Ellipses),
                typeof(Triangle),
                typeof(Rectangles),
                typeof(ClientModel)
            };
            try
            {
                string pathLibrary = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TrapeziumLibrary.dll");
                if (File.Exists(pathLibrary))
                {
                    Assembly asm = Assembly.LoadFrom(pathLibrary);
                    Type trapeziumType = asm.GetType("TrapeziumLibrary.Trapezium");
                    if (trapeziumType != null)
                    {
                        types.Add(trapeziumType);
                    }
                }
            }
            catch
            {
                
            }

            return new XmlSerializer(typeof(List<Shapes>), types.ToArray());
        }

        public List<Shapes> OpenFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return new List<Shapes>();

                var xmlSerializer = CreateShapesSerializer();

                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    var result = xmlSerializer.Deserialize(stream) as List<Shapes>;
                    return result ?? new List<Shapes>();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return new List<Shapes>();
            }
        }

        public void SaveToFile(string filePath, List<Shapes> shapes)
        {
            try
            {
                var xmlSerializer = CreateShapesSerializer();

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    xmlSerializer.Serialize(stream, shapes);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }

        public FileSystem()
        {
        }
    }
}