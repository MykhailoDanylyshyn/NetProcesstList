using System.Text;
using System.Text.Json;

namespace ClassLibrarySerialization
{
    public class SerializationDeserializerClass
    {
        public byte[] SerializeObject<T>(T obj)
        {
            string json = JsonSerializer.Serialize(obj);
            return Encoding.UTF8.GetBytes(json);
        }

        public T? DeserializeObject<T>(byte[] data, int bytesRec)
        {
            string json = Encoding.UTF8.GetString(data, 0, bytesRec);
            return JsonSerializer.Deserialize<T>(json);
        }
    }
}
