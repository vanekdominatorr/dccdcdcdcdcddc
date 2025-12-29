
using System.Collections.Generic;


sealed class CacheService
{
  
    private readonly Dictionary<string, object> cache = new Dictionary<string, object>();

  
    private static readonly CacheService instance = new CacheService();

   
    private CacheService() { }

   
    public static CacheService GetInstance()
    {
        return instance;
    }

    
    public void Add(string key, object value)
    {
        cache[key] = value;
    }

  
    public object? Get(string key)
    {
        return cache.TryGetValue(key, out var value) ? value : null;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Демонстрация работы глобального кэша (Singleton) ---");

       
        var cache1 = CacheService.GetInstance();
        var cache2 = CacheService.GetInstance();

       
        Console.WriteLine("\nДобавляем данные в кэш через первую ссылку...");
        cache1.Add("ConnectionString", "Server=.;Database=CacheDB;");
        cache1.Add("ApiKey", "XYZ12345ABC");
        Console.WriteLine("Данные 'ConnectionString' добавлены.");
        Console.WriteLine("Данные 'ApiKey' добавлены.");

      
        Console.WriteLine("\nПолучаем данные из кэша через ВТОРУЮ ссылку...");
        Console.WriteLine($"Значение по ключу 'ConnectionString': {cache2.Get("ConnectionString")}");
        Console.WriteLine($"Значение по ключу 'ApiKey': {cache2.Get("ApiKey")}");

        
        Console.WriteLine("\nПроверяем, что обе переменные ссылаются на один объект...");
        Console.WriteLine($"Результат: {object.ReferenceEquals(cache1, cache2)}");
    }
}