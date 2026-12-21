// conditions
// Console.WriteLine("Day 3");
// int attendance = 71;
// if(attendance>=75){
//     Console.WriteLine("eligible");
// }
// else{
//     Console.WriteLine("Attendance shortage");
// }
// ternary shorthand
// string status = (attendance>=75)?"Pass":"Detained";
// Console.WriteLine("You are " + status);


// Sting interpolation
//var name = "Aahana";
// Console.WriteLine($"Hello {name}");



// //while loop
// var battery =10;
// while(battery>0)
// {
//      Console.WriteLine($"Your Battery Percentage is {battery}%");
//      battery--;
// }

// string[]squads = {"Quantum compilers","Star Stack"};
// foreach(var squad in squads){
//     Console.WriteLine(squad);
// }


var attempt = 3;
start:
Console.WriteLine("Enter your name: ");
string?name=Console.ReadLine();
if(string.IsNullOrEmpty(name)){
    
    attempt--;
    if(attempt==0){
        
        goto attemptcompleted;
    }
    else{
        Console.WriteLine($"You have {attempt} attempt remain.");
        goto start;
    }
}
year:
Console.WriteLine("Enter your birth year (yyyy): ");
int.TryParse(Console.ReadLine(), out int birthYear);
// string interpolations($"")
Console.WriteLine($"Hi {name}, you are roughly {DateTime.Now.Year - birthYear} years old.");
attemptcompleted:
Console.WriteLine("Your all attempts are completed. Please try next time.");