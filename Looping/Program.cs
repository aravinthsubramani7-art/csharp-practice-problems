// Code project 1 - write code that validates integer input
// Here are the conditions that your first coding project must implement:

// Your solution must include either a do-while or while iteration.

// Before the iteration block: your solution must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.

// Inside the iteration block:

// Your solution must use a Console.ReadLine() statement to obtain input from the user.
// Your solution must ensure that the input is a valid representation of an integer.
// If the integer value isn't between 5 and 10, your code must use a Console.WriteLine() statement to prompt the user for an integer value between 5 and 10.
// Your solution must ensure that the integer value is between 5 and 10 before exiting the iteration.
// Below (after) the iteration code block: your solution must use a Console.WriteLine() statement to inform the user that their input value has been accepted.
//Output
// Enter an integer value between 5 and 10
// two
// Sorry, you entered an invalid number, please try again
// 2
// You entered 2. Please enter a number between 5 and 10.
// 7
// Your input value (7) has been accepted.

//Code Project 1
// int numbericValue = 0;
// bool validNumber = false;

// do
// {
//     Console.WriteLine("Enter an integer value between 5 and 10");
//     var readResult = Console.ReadLine();
//     validNumber = int.TryParse(readResult, out numbericValue);
//     if(validNumber)
//     {
//         if(numbericValue >= 5 && numbericValue <= 10)
//         {
//             Console.WriteLine($"Your input value ({numbericValue}) has been accepted.");
//         }
//         else
//         {
//             Console.WriteLine($"You entered {numbericValue}. Please enter a number between 5 and 10.");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Sorry, you entered an invalid number, please try again");
//     }
// } while (numbericValue < 5 || numbericValue > 10);

//---------------------------------------------------------------------------------------------------------------------------------

// Code project 2 - write code that validates string input
// Here are the conditions that your second coding project must implement:

// Your solution must include either a do-while or while iteration.

// Before the iteration block: your solution must use a Console.WriteLine() statement to prompt the user for one of three role names: Administrator, Manager, or User.

// Inside the iteration block:

// Your solution must use a Console.ReadLine() statement to obtain input from the user.
// Your solution must ensure that the value entered matches one of the three role options.
// Your solution should use the Trim() method on the input value to ignore leading and trailing space characters.
// Your solution should use the ToLower() method on the input value to ignore case.
// If the value entered isn't a match for one of the role options, your code must use a Console.WriteLine() statement to prompt the user for a valid entry.
// Below (after) the iteration code block: Your solution must use a Console.WriteLine() statement to inform the user that their input value has been accepted.
//Output
// Enter your role name (Administrator, Manager, or User)
// Admin
// The role name that you entered, "Admin" is not valid. Enter your role name (Administrator, Manager, or User)
//    Administrator
// Your input value (Administrator) has been accepted.

//Code Project 2
// string[] roles = { "Administrator", "Manager", "User" };
// string? readResult = "";
// Boolean matchFound = false;
// while (!matchFound)
// {
//     int i = 0;
//     Console.WriteLine("Enter your role name (Administrator, Manager, or User)");
//     readResult = Console.ReadLine();
//     while (i <= roles.Length - 1)
//     {
//         if (roles[i].ToLower() == readResult?.ToLower().Trim())
//         {
//             matchFound = true;
//             break;
//         }
//         i++;
//     }
//     if(!matchFound)
//     {
//         Console.Write($"The role name that you entered, \"{readResult}\" is not valid. Enter your role name (Administrator, Manager, or User)");
//     }        
// }
// Console.WriteLine($"Your input value ({readResult}) has been accepted.");

//----------------------------------------------------------------------------------------------------------------------------------

// Code project 3 - Write code that processes the contents of a string array
// Here are the conditions that your third coding project must implement:

// your solution must use the following string array to represent the input to your coding logic:

// c#
// string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
// Your solution must declare an integer variable named periodLocation that can be used to hold the location of the period character within a string.

// Your solution must include an outer foreach or for loop that can be used to process each string element in the array. The string variable that you'll process inside the loops should be named myString.

// In the outer loop, your solution must use the IndexOf() method of the String class to get the location of the first period character in the myString variable. The method call should be similar to: myString.IndexOf("."). If there's no period character in the string, a value of -1 will be returned.

// Your solution must include an inner do-while or while loop that can be used to process the myString variable.

// In the inner loop, your solution must extract and display (write to the console) each sentence that is contained in each of the strings that are processed.

// In the inner loop, your solution must not display the period character.

// In the inner loop, your solution must use the Remove(), Substring(), and TrimStart() methods to process the string information.
//Output
// I like pizza
// I like roast chicken
// I like salad
// I like all three of the menu choices

//Code Project 3
// string[] myStrings = new string[2] { "I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices" };
// int periodLocation = 0;
// var myString = "";

// for(int i = 0; i <= myStrings.Length - 1; i++)
// {           
//     myString = myStrings[i];
//     periodLocation = myString.IndexOf("."); 
//     while(periodLocation > 1)
//     {                
//         Console.WriteLine(myString.Remove(periodLocation));
//         myString = myString.Substring(periodLocation + 1).TrimStart();        
//         periodLocation = myString.IndexOf("."); 
//     } 
//     Console.WriteLine(myString);   
// }

//---------------------------------------------------------------------------------------------------------------------------------------

//Question: 
//Can we use foreach in multi-dimentional array
//Yes