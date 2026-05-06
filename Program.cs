using System;
using System.Net;
using System.IO;

class Program
{
    static void Main()
    {
        string result = CallApi("https://jsonplaceholder.typicode.com/users", "");
        Console.WriteLine(result);
    }

    static string CallApi(string baseUrl, string queryString)
    {
        string fullUrl = baseUrl + "?" + queryString;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(fullUrl);
        request.Method = "GET";
        request.ContentType = "application/json";

        try
        {
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            StreamReader reader = new StreamReader(response.GetResponseStream());
            string jsonResult = reader.ReadToEnd();
            reader.Close();
            response.Close();
            return jsonResult;
        }
        catch (WebException ex)
        {
            return "Error: " + ex.Message;
        }
    }
}