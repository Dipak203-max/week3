using System;

namespace Task2;

public class NullOperations
{
        public void PerformNullChecks()
        {
          
            String username = null;

            
            string message = (username == null) ? "Username is not available" : username;
            Console.WriteLine(message);

        
            Console.WriteLine(username ?? "Username is not available (checked using ??)");

            
            username ??= "DefaultUser";
            Console.WriteLine("Updated Username after ??= : " + username);
        }
    }