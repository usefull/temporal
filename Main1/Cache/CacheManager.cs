//using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Runtime.Caching;


namespace ICD_import_razorPages_core
{
    //        public static class CacheManager
    //        {
    //            /// <summary>
    //            /// Лист всех сохраненных ключей, которые нужно позже удалить.
    //            /// </summary>
    //            private static List<string> _savedKeys;

    //            static CacheManager()
    //            {
    //                _savedKeys = new List<string>();
    //            }

    //            /// <summary>
    //            /// Удалить из кэша объект под указанным ключом.
    //            /// </summary>
    //            /// <param name="key">Строковый ключ, соответствующий записи, которую нужно удалить.</param>
    //            public static void Delete(string key)
    //            {
    //                HttpRuntime.Cache.Remove(key);
    //            }

    //            /// <summary>
    //            /// Удалить из кэша все объекты, ключ которых начинается с заданной строки.
    //            /// </summary>
    //            /// <param name="startingKey">Строка для поиска</param>
    //            public static void DeleteStartingWith(string startingKey)
    //            {
    //                var en = CacheEntry.Cache.GetEnumerator();
    //                var toRemove = new List<string>();

    //                // Пробегаемся по всему кэшу и находим что удалить.
    //                while (en.MoveNext())
    //                {
    //                    string key = en.Key.ToString();

    //                    if (key.StartsWith(startingKey))
    //                    {
    //                        toRemove.Add(key);
    //                    }
    //                }

    //                // Удаляем.
    //                foreach (var key in toRemove)
    //                {
    //                    HttpRuntime.Cache.Remove(key);
    //                }

    //                // Поможем GC?
    //                toRemove.Clear();
    //            }

    //            /// <summary>
    //            /// Сохранен ли указанный ключ в кэше.
    //            /// </summary>
    //            /// <param name="key">Ключ для поиска.</param>
    //            /// <returns>true если существует, false если нет</returns>
    //            public static bool Exists(string key)
    //            {
    //                return HttpRuntime.Cache.Get(key) != null;
    //            }

    //            /// <summary>
    //            /// Получить объект, сохраненный под указанным ключем.
    //            /// </summary>
    //            /// <typeparam name="T">Тип объекта.</typeparam>
    //            /// <param name="key">Ключ</param>
    //            /// <returns>Объект, или null, в случае если данного объекта нету в кэше.</returns>
    //            public static T Get<T>(string key)
    //            {
    //                object obj = HttpRuntime.Cache.Get(key);

    //                if (obj != null)
    //                {
    //                    return (T)obj;
    //                }

    //                return default(T);
    //            }

    //            /// <summary>
    //            /// Возвращает список ключей начинающихся с заданной строки.
    //            /// </summary>
    //            /// <param name="startingKey">Строка для поиска.</param>
    //            /// <returns>Список ключей.</returns>
    //            public static List<string> GetStartingWith(string startingKey)
    //            {
    //                var enumerator = HttpRuntime.Cache.GetEnumerator();
    //                var result = new List<string>();

    //                // Пробегаемся по всему кэшу и находим что удалить.
    //                while (enumerator.MoveNext())
    //                {
    //                    string key = enumerator.Key.ToString();
    //                    if (key.StartsWith(startingKey))
    //                        result.Add(key);
    //                }

    //                return result;
    //            }

    //            /// <summary>
    //            /// Записать объект в кэш.
    //            /// </summary>
    //            /// <typeparam name="T">Тип объекта</typeparam>
    //            /// <param name="key">Ключ</param>
    //            /// <param name="data">Объект</param>
    //            public static void Write<T>(string key, T data)
    //            {
    //                HttpRuntime.Cache.Insert(key, data);
    //            }

    //            /// <summary>
    //            /// Записать объект в кэш.
    //            /// При этом объект будет автоматический очищен, когда тип T будет изменен в базе.
    //            /// </summary>
    //            /// <typeparam name="T">Тип объекта</typeparam>
    //            /// <param name="key">Ключ</param>
    //            /// <param name="data">Объект</param>
    //            public static void WriteAutoWatch<T>(string key, T data)
    //            {
    //                // Записываем объект.
    //                Write<T>(key, data);

    //                // Если объект записывается впервые 
    //                if (!_savedKeys.Contains(key))
    //                {
    //                    Type ttype = typeof(T);
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Create, (item, args) => CacheManager.Delete(key));
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Delete, (item, args) => CacheManager.Delete(key));
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Update, (item, args) => CacheManager.Delete(key));
    //                    _savedKeys.Add(key);
    //                }
    //            }

    //            /// <summary>
    //            /// Записать объект в кэш. При этом в кеш записывается список объектов, при этом кеш будет обновляться при удалении, создании и обновлении объектов наблюдаемого типа. 
    //            /// При этом объект будет автоматически очищен, когда тип T будет изменен в базе. 
    //            /// </summary>
    //            /// <typeparam name="T">наблюдаемый тип</typeparam>
    //            /// <param name="key">ключ</param>
    //            /// <param name="data">список объектов наблюдаемого типа </param>
    //            public static void WriteListAutoWatch<T>(string key, List<T> data)
    //            {
    //                // Записываем объект.
    //                Write<List<T>>(key, data);

    //                // Если объект записывается впервые 
    //                if (!_savedKeys.Contains(key))
    //                {
    //                    Type ttype = typeof(T);
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Create, (item, args) => CacheManager.Delete(key));
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Delete, (item, args) => CacheManager.Delete(key));
    //                    EventSystem.AddTypedHandler(ttype, PossibleEventAction.Update, (item, args) => CacheManager.Delete(key));
    //                    _savedKeys.Add(key);
    //                }
    //            }

    //            /// <summary>
    //            /// Получить уникальный ключ для данной функции с данними аргументами.
    //            /// </summary>
    //            /// <param name="args">Аргументы функции.</param>
    //            /// <returns></returns>
    //            public static string CurrentCacheKey(params object[] args)
    //            {
    //                // Получаем предыдущий фрейм из стека вызовов, для этого 
    //                // пропускаем один элемент (потому что текущая функция - stacktrace[0], а нужно stacktrace[1])
    //                string name = new StackFrame(1, true).GetMethod().Name;
    //                string finalLine = name;

    //                foreach (var item in args)
    //                {
    //                    string line = "";

    //                    if (item == null)
    //                    {
    //                        line = "null";
    //                    }
    //                    else
    //                    {
    //                        // TODO: здесь может быть ошибка с листами.
    //                        var type = item.GetType();

    //                        if (type.IsArray)
    //                        {
    //                            IEnumerable items = item as IEnumerable;
    //                            string innerLine = "";
    //                            bool first = true;

    //                            foreach (var arrayItem in items)
    //                            {
    //                                // string.Join() - это видимо следующий этап.
    //                                string value = arrayItem == null ? "null" : arrayItem.ToString();
    //                                innerLine += string.Format("{0}{1}", first ? "" : "|", value);
    //                            }

    //                            line = innerLine;
    //                        }
    //                        else
    //                        {
    //                            line = item.ToString();
    //                        }
    //                    }

    //                    finalLine += "_" + line;
    //                }

    //                return finalLine;
    //            }

    //            /// <summary>
    //            /// Объеденить указанные элементы в ключ.
    //            /// </summary>
    //            /// <param name="args"></param>
    //            /// <returns></returns>
    //            public static string ConcatCacheKey(params object[] args)
    //            {
    //                return string.Join("_", args);
    //            }
    //        }
    //    }


    public static class CacheManager
    {
        private static ObjectCache Cache;

        static CacheManager()
        {
            Cache = MemoryCache.Default;
        }

        /// <summary>
        /// Удалить из кэша объект под указанным ключом.
        /// </summary>
        /// <param name="key">Строковый ключ, соответствующий записи, которую нужно удалить.</param>
        public static void Delete(string key)
        {
            Cache.Remove(key);
        }

        /// <summary>
        /// Очистить кеш.
        /// </summary>
        public static void DeleteAll()
        {
            foreach (var element in Cache)
            {
                Cache.Remove(element.Key);
            }
        }

        /// <summary>
        /// Сохранен ли указанный ключ в кэше.
        /// </summary>
        /// <param name="key">Ключ для поиска.</param>
        /// <returns>true если существует, false если нет</returns>
        public static bool Exists(string key)
        {
            return Cache.Contains(key);
        }

        /// <summary>
        /// Записать объект в кэш.
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="key">Ключ</param>
        /// <param name="data">Объект</param>
        public static void Write<T>(string key, T data)
        {
            Cache.Set(key, data, new CacheItemPolicy());
        }

        /// <summary>
        /// Получить объект, сохраненный под указанным ключем.
        /// </summary>
        /// <typeparam name="T">Тип объекта.</typeparam>
        /// <param name="key">Ключ</param>
        /// <returns>Объект, или null, в случае если данного объекта нету в кэше.</returns>
        public static T Get<T>(string key)
        {
            object obj = Cache[key];

            if (obj != null)
            {
                return (T)obj;
            }

            return default(T);
        }
    }
}