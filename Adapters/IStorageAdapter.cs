using System;
using System.Collections.Generic;
using System.Text;

namespace task_5.Adapters
{
    public interface IStorageAdapter
    {
        List<string> ListFiles(string path);
        string ReadFile(string path); // сделаем возвращающим содержимое файла
        void WriteFile(string path, string content);
        void DeleteFile(string path);
    }
    public interface IAdaptingInterface : IForAdapter
    {
        string SomeOtherFunction(string path);
    }
}
