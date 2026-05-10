//void text_About()
//{
   /*
   UFH8N - Sun 10/05/2026
   ** This files is not executable and only contains notes to help run the program

   https://www.youtube.com/watch?v=YbRe4iIVYJk
   ASP.NET Core Full Course For Beginners (.NET 10)
   This is a 3h:27m:32s video by Julio Casal (https://www.youtube.com/@juliocasal)

   Despite starting this study ??/??/???. I note 17/04/2026 was 25 Pages

   The point of this C# class is for notes and documentation.

   There are probably  better ways to document.

   This ignores the code prior 2:08:03 and starts at Page 130 Pages.
   I can do another project were step by step

   The point of this upload is to contrast between In Memory Data 
   and a real SQLite Database. This will cover to 2:08:03.

   Upload #2 will cover to 3:14:23 
   */   
//}

//void text_Upload1()
//{
  /*
  ** Upload #1
   This project is for:

   The first upload is from the 2:08:03 
   At this point we have the endpoints working in a temporary in memory data storage.
   SQLite has been installed along with the 'SQLite' extension by alexcuzz
   There has been a lot of work before this. 
   At this point the file was 130 pages.
   This program is called GameStore.Api and it shares the Solution with BlazzorApp1
   It is not my intention to add BlazzorApp1 to this GitHub.

   About the Program
   The Source files for me where at: 
   C:\Users\***\VSCode\ASP\GameStore.Api
   *** Represents my personal account
   It is 65.7MB, 215 Files and 104 Folders
   A lot for a small API

   To use this Program (About the Setup).
   #1 Guess you need first get the code and then state where it is: File --> Open Folder
   #2 Your console will start at: 
   PS C:\Users\***\VSCode\ASP> 
   *** Represents my personal account
   #3 CD into GameStore.Api
      cd GameStore.Api
   #4 Run the Server with dotnet run
      dotnet run
      You can kill the server with: CTRL + C in  the Terminal
      Remember at this point the data is stored only in Memory, it will not persist for the next time.
   #5 During the 130 pages prior we created games.http 
      with the use of 'REST Client' extension by Huachao Mao 
      and also 'Live Server' Extension by RitWick Dey
      Click 'Send Request' for Each HTTP Verb correctly. Eg:/ To find a game we first must create a game.
  */ 
//}

//void text_Upload1_Usage()
//{
   /*
   To use this Program  (For Real)
   Inside of games.http 
   ** Note the behaviour can be confusing at times but that is standard for the REST API's

   Keep in mind with games.http you do not:
   #1 Save that file
   #2 Restart Server
   #3 Database handles the ID

   #1 Click 'Send Request' on: GET http://localhost:5062/games
      You will see the three games.
   Response is: 200 OK
   And you see three games: Street Fighter II, Final Fantasty VII Rebirth, Astro Bot
   ** Did I use or him use Fantasty rather than Fantasy

   #2 Click 'Send Request' on: GET http://localhost:5062/games/1
   Response is: 200 OK
   And you see one game: Street Fighter II
   What if the game does not exist?
   Eg:
   GET http://localhost:5062/games/12
   404 Not Found

   #3 Click 'Send Request' on: POST http://localhost:5062/games
   Remember you need the body too.
   Response is: 201 Created
   And you see one game: Super Mario Bros. Wonder
   You may want to do: http://localhost:5062/games
   ** Potential Problem - There is no check for duplicates

   #4 Click 'Send Request' on: PUT http://localhost:5062/games/1
   Remember you need something at that ID for it to work
   Remember you need the body too.
   Response is: 
   204 No Content
   It is confusing but thus is how we are being taught.
   Do: http://localhost:5062/games/1
   " Street Figher II Turbo
   ** Did I use or him use Figher rather than Fighter
   " It was: Street Fighter II
   What if the game does not exist
   PUT http://localhost:5062/games/12
   404 Not Found

   #5 Click 'Send Request' on: DELETE http://localhost:5062/games/1
   Response is: 
   ** Hint, you may want to check the ID is what you expect. 
   ** Eg:/ http://localhost:5062/games/???
   ** ??? What ever the id is

   ** At Present there is a potential problem.
   We allow duplicate POST requests

   #6 If required you can change the games.http file.
      Eg:
      DELETE http://localhost:5062/games/6
   Response is:
   204 No Content
   What if the game does not exist
   DELETE http://localhost:5062/games/10
   204 No Content

   ToDo: Do the edge case.
   ##1 - GET a game that does not exist    | Above
   ##2 - DELETE a game that does not exist | Above
   ##3 - Consider the POST for Duplicates  | Above - To Consider
   ##4 - PUT for game that does not exist. | Above
   */   
//}

//void text_Upload2()
//{
   /*
     Cover Upload #2 from 2:08:03 to 3:14:23 
   */
//}