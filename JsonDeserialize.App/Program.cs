using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;

namespace JsonDeserialize.App
{
    class Program
    {
        static void Main(string[] args)
        {
            var jsonUrl = @"http://agl-developer-test.azurewebsites.net/people.json";
            var jsonArrayString = string.Empty;

            using (WebClient wc = new WebClient())
            {
                jsonArrayString = wc.DownloadString(jsonUrl);
                //Console.WriteLine(jsonArrayString);
            }

            if (jsonArrayString != string.Empty)
            {
                var peoples = JsonExtensions.DeserializeArray(jsonArrayString);
                //Console.WriteLine(peoples.Count);

                var output = new Dictionary<string, List<string>>();
                output.Add("Male", new List<string>());
                output.Add("Female", new List<string>());

                foreach (People people in peoples)
                {
                    var pets = people.Pets;
                    if (pets !=null )
                    {
                        var cats = people.Pets.Where(p => p.Type == "Cat").Select(p => p.Name).ToList();
                        if (cats.Any())
                        {
                            output[people.Gender].AddRange(cats);
                            //cats.ForEach(Console.WriteLine);
                        }
                    }
                }

                Console.WriteLine("Male");
                output["Male"].OrderBy(c => c).ToList().ForEach(c => Console.WriteLine("* {0}", c));
                Console.WriteLine();
                Console.WriteLine("Female");
                output["Female"].OrderBy(c => c).ToList().ForEach(c => Console.WriteLine("* {0}", c));
            }
           
        }
    }
}
