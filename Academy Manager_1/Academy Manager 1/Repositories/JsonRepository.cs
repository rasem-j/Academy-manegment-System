using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Academy_Manager_1.Repositories
{
    public class JsonRepository<T>
    {

        
        private string _filePath;



        public JsonRepository(string filePath)
        {
            _filePath = filePath;

        }

        public List<T> LoadAll()
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                return JsonConvert.DeserializeObject<List<T>>(json);

            }
            else
            {

                return new List<T>();
            }

        }
        public void SaveAll(List<T> items)
        {
            File.WriteAllText(_filePath, 
              JsonConvert.SerializeObject(items));
        }
    }
}
