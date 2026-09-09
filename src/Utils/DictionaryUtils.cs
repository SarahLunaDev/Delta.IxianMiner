namespace Delta.Utils
{

    using System.Collections.Specialized;

    public static class DictionaryUtils
    {
        
        public static void AddOrUpdate<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value) where TKey : notnull
        {
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, value);
            }
            dictionary[key] = value;
        }

        public static void AddOrDiscard<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key, TValue value) where TKey : notnull
        {
            if (!dictionary.ContainsKey(key))
            {
                dictionary.Add(key, value);
            }
        }

        public static IReadOnlyDictionary<String, String> ToReadOnlyDictionary(this NameValueCollection headers)
        {
            var result = new Dictionary<String, String>(StringComparer.OrdinalIgnoreCase);

            foreach (String? key in headers.AllKeys)
            {
                if (String.IsNullOrWhiteSpace(key))
                    continue;

                result[key] = headers[key] ?? String.Empty;
            }

            return result;
        }

    }

}