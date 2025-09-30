using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Text.RegularExpressions;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.Controllers
{
    public class SystemAdminUserADController : SystemAdminUserADAuthConfigController
    {

        private readonly SystemAdminUserADModel _User = new();


        public SystemAdminUserADModel GetUser(string username, string pwd)
        {


            string domainAndUsername = SystemAdminUserADAuthConfigController.domain + @"\" + username;
            DirectoryEntry entry = new($"{SystemAdminUserADAuthConfigController.path}{SystemAdminUserADAuthConfigController.domain}", domainAndUsername, pwd);

            try
            {

                object obj = entry.NativeObject;

                DirectorySearcher search = new(entry)
                {
                    Filter = "(SAMAccountName=" + username + ")"
                };

                SearchResult result = search.FindOne();

                if (null == result)
                {
                    _User.Run = null;
                }
                else
                {
                    entry = result.GetDirectoryEntry();
                    _User.UserName = entry.Properties["sAMAccountName"].Count > 0 ? (string)entry.Properties["sAMAccountName"][0] : "";
                    _User.FullName = entry.Properties["name"].Count > 0 ? (string)entry.Properties["name"][0] : "";
                    _User.Title = entry.Properties["title"].Count > 0 ? (string)entry.Properties["title"][0] : "";
                    _User.Run = entry.Properties["postalCode"].Count > 0 ? Regex.Replace((string)result.Properties["postalCode"][0], @"[^0-9kK\-]+", "") : "";
                    _User.Email = entry.Properties["mail"].Count > 0 ? (string)entry.Properties["mail"][0] : "";
                    _User.Department = entry.Properties["department"].Count > 0 ? (string)entry.Properties["department"][0] : "";
                    _User.PhoneNumber = entry.Properties["telephoneNumber"].Count > 0 ? (string)entry.Properties["telephoneNumber"][0] : "";
                    _User.CenterCost = entry.Properties["st"].Count > 0 ? (string)entry.Properties["st"][0] : "";
                    _User.BirthDate = entry.Properties["postOfficeBox"].Count > 0 ? (string)entry.Properties["postOfficeBox"][0] : "";
                    _User.City = entry.Properties["l"].Count > 0 ? (string)entry.Properties["l"][0] : "";
                  
                     
                }

            }
            catch (Exception e)
            {
                _User.Run = null;
                Console.WriteLine("Excepción " + e.Message);
            }
            finally
            {
               
                Console.WriteLine("finally en auth");
            }

            return _User;
        }


        public static List<SystemAdminUserADModel> GetUsers()
        {
            List<SystemAdminUserADModel> users = new();
            using (DirectoryEntry searchRoot = new(SystemAdminUserADAuthConfigController.path + SystemAdminUserADAuthConfigController.domain))
            using (DirectorySearcher directorySearcher = new(searchRoot))
            {
                directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user))";
                directorySearcher.PropertiesToLoad.Add("name");
                directorySearcher.PropertiesToLoad.Add("title");
                directorySearcher.PropertiesToLoad.Add("postalCode");
                directorySearcher.PropertiesToLoad.Add("mail");
                directorySearcher.PropertiesToLoad.Add("department");
                directorySearcher.PropertiesToLoad.Add("telephoneNumber");
                directorySearcher.PropertiesToLoad.Add("st");
                directorySearcher.PropertiesToLoad.Add("postOfficeBox");
                directorySearcher.PropertiesToLoad.Add("l");
                directorySearcher.PropertiesToLoad.Add("sAMAccountName");
                directorySearcher.PropertiesToLoad.Add("userAccountControl");
                directorySearcher.PropertiesToLoad.Add("memberOf");
                /*
                string filePath = @"C:\member-of.csv";
                string directoryPath = Path.GetDirectoryName(filePath);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }*/

                using SearchResultCollection searchResultCollection = directorySearcher.FindAll();
                foreach (SearchResult searchResult in searchResultCollection)
                {

                    if (searchResult.Properties["postalCode"].Count > 0) // solo si tiene run
                    {
                        var user = new SystemAdminUserADModel
                        {
                            Run = (string)searchResult.Properties["postalCode"][0],// Regex.Replace((string)searchResult.Properties["postalCode"][0], @"[^0-9kK]+", ""),
                            FullName = searchResult.Properties["name"].Count > 0 ? (string)searchResult.Properties["name"][0] : "",
                            Title = searchResult.Properties["title"].Count > 0 ? (string)searchResult.Properties["title"][0] : "",
                            Email = searchResult.Properties["mail"].Count > 0 ? (string)searchResult.Properties["mail"][0] : "",
                            Department = searchResult.Properties["department"].Count > 0 ? (string)searchResult.Properties["department"][0] : "",
                            PhoneNumber = searchResult.Properties["telephoneNumber"].Count > 0 ? (string)searchResult.Properties["telephoneNumber"][0] : "",
                            CenterCost = searchResult.Properties["st"].Count > 0 ? (string)searchResult.Properties["st"][0] : "",
                            BirthDate = searchResult.Properties["postOfficeBox"].Count > 0 ? (string)searchResult.Properties["postOfficeBox"][0] : "",
                            City = searchResult.Properties["l"].Count > 0 ? (string)searchResult.Properties["l"][0] : "",
                            UserName = searchResult.Properties["sAMAccountName"].Count > 0 ? (string)searchResult.Properties["sAMAccountName"][0] : "",
                            Estado = searchResult.Properties["userAccountControl"].Count > 0 ? (int)searchResult.Properties["userAccountControl"][0] : 0

                        };

                        // 
                        // ESTANDARIZACIÓN DE DATOS
                        //
                         
                        // RUN
                        /**
                        if(user.Run.Contains(".")){

                            Console.WriteLine($"Usuario encontrado {user.Run} {user.CenterCost} - {user.Run.Replace(".","")}");
                            //StandarRun(user.UserName, user.Run.Replace(".",""));
                        }
                        */
                       
                        // CENTRO DE COSTO
                        /**
                        if(user.CenterCost.Contains("CP")){

                            Console.WriteLine($"{user.CenterCost}");
                            ////StandarCenterCost(user.UserName,"GAV0231 - TIC");
                        }
                        */
                       


                        /* member of*/

                        /**
                        if (searchResult.Properties["memberOf"].Count > 0)
                        {

                            Console.WriteLine("existe member of");
                            Console.WriteLine(searchResult.Properties["memberOf"]);
                            using (StreamWriter writer = new StreamWriter(filePath, append: true))
                            {
                                foreach (string key in searchResult.Properties["memberOf"])
                                {
                                    Console.WriteLine($"{user.UserName}, {key.ToString()}");

                                    //string op1 = (string)JsonConvert.SerializeObject(objPersonasGV);

                                    writer.WriteLine($"{user.Estado.ToString()} \t {user.UserName} \t {key.ToString()}");
                                }
                            }

                        }
                        else
                        {
                            //Console.WriteLine("no existe member of");

                        }
                        */

                        /*end memeber of*/

                        /*
                        foreach (string strProperty in searchResult.Properties.PropertyNames)
                        {
                            Console.WriteLine("{0}", strProperty);
                        }*/
                      


                        if (user.Estado == 512)
                        {
                            users.Add(user);
                        }



                    }
                }
            }

            return users;
        }


        public static void StandarCenterCost(string userName, string newCenterCost)
        {
            try
            {

                DirectoryEntry directoryEntry = new DirectoryEntry(SystemAdminUserADAuthConfigController.path + SystemAdminUserADAuthConfigController.domain);

                DirectorySearcher searcher = new DirectorySearcher(directoryEntry)
                {
                    Filter = $"(SAMAccountName={userName})"
                };

                SearchResult result = searcher.FindOne();
                if (result != null)
                {
                    DirectoryEntry user = result.GetDirectoryEntry();
                    //user.Properties["st"].Value = newCenterCost;
                    //user.CommitChanges();
                    Console.WriteLine($"Usuario encontrado {userName} {newCenterCost}");
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("Excepción " + e.Message);
            }
        }

        public static void StandarRun(string userName, string newRun)
        {
            try
            {

                DirectoryEntry directoryEntry = new DirectoryEntry(SystemAdminUserADAuthConfigController.path + SystemAdminUserADAuthConfigController.domain);

                DirectorySearcher searcher = new DirectorySearcher(directoryEntry)
                {
                    Filter = $"(SAMAccountName={userName})"
                };

                SearchResult result = searcher.FindOne();
                if (result != null)
                {
                    
                    DirectoryEntry user = result.GetDirectoryEntry();
                    
                     //user.Properties["postalCode"].Value = newRun;
                     //user.CommitChanges();
                    Console.WriteLine($"Usuario encontrado {userName} {newRun}");

                }


            }
            catch (Exception e)
            {
                Console.WriteLine("Excepción " + e.Message);
            }
        }


    }
}
