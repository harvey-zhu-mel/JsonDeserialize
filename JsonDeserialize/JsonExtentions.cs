using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;


namespace JsonDeserialize
{
    public static class JsonExtensions
    {
        /// <summary>
        /// Deserialize a Json string to People
        /// </summary>
        /// <param name="jsonString">JSON Object in string to deserialize</param>
        public static People DeserializeJson(string jsonString)
        {
            var people = JsonConvert.DeserializeObject<People>(jsonString);
            return people;
        }

        /// <summary>
        /// Deserialize a json string array to a List<People>
        /// </summary>
        /// <param name="jsonArrayString">JSON Objects in string to deserialize</param>
        public static List<People> DeserializeArray(string jsonArrayString)
        {
            var peoples = new List<People>();

            var jsonArray = JArray.Parse(jsonArrayString);
            peoples.AddRange(jsonArray.Select(jsonObj => DeserializeJson(jsonObj.ToString())));
            return peoples;
        }
    }
}