using Microsoft.EntityFrameworkCore;
using SimpleQuiz.Domain.Entities;
using SimpleQuiz.Domain.Enums;

namespace SimpleQuiz.Infrastructure.Persistence.SeedData {
    public static class QuestionSeeder {
        public static async Task SeedAsync(AppDbContext context) {
            // Check if questions already exist - if so, skip seeding
            if (await context.Questions.AnyAsync()) return;

            var questions = new List<Question>
            {
                // ==================== Original Questions ====================
                CreateQuestion("What is the capital of Egypt?",
                    ("Cairo", true), ("Alexandria", false),
                    ("Giza", false), ("Aswan", false)),

                CreateQuestion("What is 7 × 8?",
                    ("56", true), ("54", false),
                    ("48", false), ("64", false)),

                CreateQuestion("Which programming language is primarily used to build Android applications?",
                    ("Kotlin", true), ("Swift", false),
                    ("C#", false), ("Python", false)),

                CreateQuestion("Which protocol is used for web browsing?",
                    ("HTTP", true), ("FTP", false),
                    ("SMTP", false), ("SSH", false)),

                CreateQuestion("What is the approximate value of Pi (π)?",
                    ("3.14", true), ("3.12", false),
                    ("3.16", false), ("3.18", false)),

                CreateQuestion("Who invented the electric light bulb?",
                    ("Thomas Edison", true), ("Nikola Tesla", false),
                    ("Albert Einstein", false), ("Alexander Bell", false)),

                CreateQuestion("What is the largest planet in our solar system?",
                    ("Jupiter", true), ("Saturn", false),
                    ("Earth", false), ("Uranus", false)),

                CreateQuestion("How many sides does a triangle have?",
                    ("3", true), ("4", false),
                    ("5", false), ("6", false)),

                CreateQuestion("What is the chemical symbol for Gold?",
                    ("Au", true), ("Ag", false),
                    ("Fe", false), ("Cu", false)),

                CreateQuestion("Which of the following is a relational database management system (RDBMS)?",
                    ("SQL Server", true), ("MongoDB", false),
                    ("Redis", false), ("Cassandra", false)),

                CreateQuestion("What is the result of 2^10?",
                    ("1024", true), ("512", false),
                    ("2048", false), ("256", false)),

                // ==================== Programming Questions (100+ Questions) ====================
                
                // ----- C# & .NET (15 Questions) -----
                CreateQuestion("What is the correct way to declare a variable in C#?",
                    ("int x = 5;", true), ("x = 5;", false),
                    ("var x := 5;", false), ("int x => 5;", false)),

                CreateQuestion("Which keyword is used to inherit a class in C#?",
                    (":", true), ("extends", false),
                    ("inherits", false), ("base", false)),

                CreateQuestion("What is the default access modifier for a class in C#?",
                    ("internal", true), ("public", false),
                    ("private", false), ("protected", false)),

                CreateQuestion("Which of the following is NOT a value type in C#?",
                    ("string", true), ("int", false),
                    ("bool", false), ("char", false)),

                CreateQuestion("What does LINQ stand for?",
                    ("Language Integrated Query", true), ("Language Internet Query", false),
                    ("Linked Interactive Query", false), ("Logical Index Query", false)),

                CreateQuestion("Which method is called when an object is garbage collected?",
                    ("Finalize", true), ("Dispose", false),
                    ("Close", false), ("Destroy", false)),

                CreateQuestion("What is the correct way to handle exceptions in C#?",
                    ("try-catch-finally", true), ("try-catch-except", false),
                    ("try-except-finally", false), ("catch-throw-finally", false)),

                CreateQuestion("What does 'async' keyword do?",
                    ("Marks method as asynchronous", true), ("Makes method faster", false),
                    ("Creates a new thread", false), ("Runs method in background", false)),

                CreateQuestion("Which interface is used for foreach iteration?",
                    ("IEnumerable", true), ("ICollection", false),
                    ("IList", false), ("IQueryable", false)),

                CreateQuestion("What is the base class for all exceptions in .NET?",
                    ("Exception", true), ("SystemException", false),
                    ("ApplicationException", false), ("BaseException", false)),

                CreateQuestion("What does 'var' keyword do?",
                    ("Implicitly typed local variable", true), ("Creates a variant", false),
                    ("Declares a global variable", false), ("Creates a constant", false)),

                CreateQuestion("Which attribute is used to mark a method as a Web API endpoint?",
                    ("[HttpGet]", true), ("[WebMethod]", false),
                    ("[ApiMethod]", false), ("[RouteMethod]", false)),

                CreateQuestion("What is the purpose of Dependency Injection?",
                    ("Decouple object creation from usage", true), ("Increase performance", false),
                    ("Simplify syntax", false), ("Enable multiple inheritance", false)),

                CreateQuestion("Which keyword prevents a class from being inherited?",
                    ("sealed", true), ("static", false),
                    ("abstract", false), ("private", false)),

                CreateQuestion("What does EF Core stand for?",
                    ("Entity Framework Core", true), ("Extended Framework Core", false),
                    ("Entity Function Core", false), ("Enhanced Framework Core", false)),

                // ----- JavaScript & TypeScript (15 Questions) -----
                CreateQuestion("How do you declare a variable in JavaScript?",
                    ("let x = 5;", true), ("var x := 5;", false),
                    ("x = 5", false), ("int x = 5;", false)),

                CreateQuestion("What is the correct way to write a function in JavaScript?",
                    ("function myFunction() {}", true), ("def myFunction() {}", false),
                    ("func myFunction() {}", false), ("create myFunction() {}", false)),

                CreateQuestion("What does '=== ' operator do?",
                    ("Strict equality (value and type)", true), ("Assignment", false),
                    ("Loose equality", false), ("Type conversion", false)),

                CreateQuestion("Which company developed TypeScript?",
                    ("Microsoft", true), ("Google", false),
                    ("Facebook", false), ("Apple", false)),

                CreateQuestion("What does 'async/await' do?",
                    ("Handle asynchronous operations", true), ("Create classes", false),
                    ("Define interfaces", false), ("Handle errors", false)),

                CreateQuestion("What is the output of 'typeof null'?",
                    ("object", true), ("null", false),
                    ("undefined", false), ("number", false)),

                CreateQuestion("Which method adds an element to the end of an array?",
                    ("push()", true), ("pop()", false),
                    ("shift()", false), ("unshift()", false)),

                CreateQuestion("What is Closure in JavaScript?",
                    ("Function with access to outer scope", true), ("Closing a file", false),
                    ("Ending a loop", false), ("Destroying an object", false)),

                CreateQuestion("What does the 'this' keyword refer to?",
                    ("Current execution context", true), ("Global object always", false),
                    ("Parent function", false), ("Window object", false)),

                CreateQuestion("Which symbol is used for template literals?",
                    ("Backticks (`)", true), ("Single quotes ('')", false),
                    ("Double quotes (\"\")", false), ("Parentheses ()", false)),

                CreateQuestion("What is the purpose of 'use strict'?",
                    ("Enforce stricter parsing and error handling", true), ("Use newer syntax", false),
                    ("Enable debugging", false), ("Improve performance", false)),

                CreateQuestion("What is the difference between 'let' and 'var'?",
                    ("let has block scope", true), ("var has block scope", false),
                    ("let is for constants", false), ("var is deprecated", false)),

                CreateQuestion("What does the 'map()' method return?",
                    ("New array", true), ("Modified original array", false),
                    ("Object", false), ("String", false)),

                CreateQuestion("What is TypeScript?",
                    ("Typed superset of JavaScript", true), ("JavaScript framework", false),
                    ("New programming language", false), ("Database", false)),

                CreateQuestion("What does the 'spread' operator (...) do?",
                    ("Expands iterable into elements", true), ("Spreads errors", false),
                    ("Creates a copy", false), ("Merges objects", false)),

                // ----- SQL & Databases (15 Questions) -----
                CreateQuestion("What does SQL stand for?",
                    ("Structured Query Language", true), ("Simple Query Language", false),
                    ("Standard Query Language", false), ("System Query Language", false)),

                CreateQuestion("Which command is used to retrieve data from a database?",
                    ("SELECT", true), ("GET", false),
                    ("EXTRACT", false), ("RETRIEVE", false)),

                CreateQuestion("What is a Primary Key?",
                    ("Unique identifier for a record", true), ("Foreign reference", false),
                    ("Index", false), ("Constraint only", false)),

                CreateQuestion("What does 'JOIN' do?",
                    ("Combines rows from multiple tables", true), ("Deletes rows", false),
                    ("Updates rows", false), ("Creates tables", false)),

                CreateQuestion("What does 'NULL' represent?",
                    ("Missing or unknown value", true), ("Zero", false),
                    ("Empty string", false), ("False", false)),

                CreateQuestion("Which clause filters groups in SQL?",
                    ("HAVING", true), ("WHERE", false),
                    ("GROUP BY", false), ("ORDER BY", false)),

                CreateQuestion("What is an Index used for?",
                    ("Speed up data retrieval", true), ("Delete duplicates", false),
                    ("Enforce constraints", false), ("Backup data", false)),

                CreateQuestion("What does 'ACID' stand for?",
                    ("Atomicity, Consistency, Isolation, Durability", true), ("Atomic, Consistent, Isolated, Durable", false),
                    ("Acknowledge, Commit, Isolate, Delete", false), ("All Commits Isolated Data", false)),

                CreateQuestion("What is a Foreign Key?",
                    ("References primary key of another table", true), ("Main key of table", false),
                    ("Unique constraint", false), ("Index type", false)),

                CreateQuestion("What does 'TRUNCATE' do?",
                    ("Removes all rows from a table", true), ("Deletes table structure", false),
                    ("Removes specific rows", false), ("Drops database", false)),

                CreateQuestion("What is the difference between 'INNER JOIN' and 'LEFT JOIN'?",
                    ("INNER returns matches only, LEFT returns all left rows", true), ("They are the same", false),
                    ("LEFT is faster", false), ("INNER is deprecated", false)),

                CreateQuestion("What does 'GROUP BY' do?",
                    ("Groups rows with same values", true), ("Orders results", false),
                    ("Filters results", false), ("Limits results", false)),

                CreateQuestion("What is a Stored Procedure?",
                    ("Precompiled SQL code stored in database", true), ("Temporary table", false),
                    ("View", false), ("Index type", false)),

                CreateQuestion("What is Database Normalization?",
                    ("Organizing data to reduce redundancy", true), ("Backup process", false),
                    ("Encryption method", false), ("Indexing strategy", false)),

                CreateQuestion("What does 'UNION' do?",
                    ("Combines results of two or more queries", true), ("Merges tables", false),
                    ("Joins tables", false), ("Creates views", false)),

                // ----- Python (10 Questions) -----
                CreateQuestion("How do you create a list in Python?",
                    ("my_list = [1, 2, 3]", true), ("my_list = {1, 2, 3}", false),
                    ("my_list = (1, 2, 3)", false), ("my_list = <1, 2, 3>", false)),

                CreateQuestion("What is PEP 8?",
                    ("Python style guide", true), ("Python error handler", false),
                    ("Python package", false), ("Python version", false)),

                CreateQuestion("What does 'pip' stand for?",
                    ("Pip Installs Packages", true), ("Python Install Program", false),
                    ("Package Index Python", false), ("Python Index Package", false)),

                CreateQuestion("What is the correct way to define a class in Python?",
                    ("class MyClass:", true), ("def MyClass():", false),
                    ("create MyClass:", false), ("new MyClass:", false)),

                CreateQuestion("What does 'self' represent?",
                    ("Instance of the class", true), ("Static variable", false),
                    ("Global variable", false), ("Module reference", false)),

                CreateQuestion("What is a decorator in Python?",
                    ("Function that modifies another function", true), ("Design pattern", false),
                    ("Class method", false), ("Variable type", false)),

                CreateQuestion("What is the difference between list and tuple?",
                    ("Lists are mutable, tuples are immutable", true), ("Tuples are mutable", false),
                    ("Both are mutable", false), ("Both are immutable", false)),

                CreateQuestion("What does 'lambda' do?",
                    ("Creates anonymous function", true), ("Imports module", false),
                    ("Defines class", false), ("Creates variable", false)),

                CreateQuestion("What is Django?",
                    ("Python web framework", true), ("Database", false),
                    ("Frontend framework", false), ("Package manager", false)),

                CreateQuestion("What does 'if __name__ == '__main__'' do?",
                    ("Checks if script is run directly", true), ("Imports module", false),
                    ("Defines main function", false), ("Creates package", false)),

                // ----- Web Development & APIs (15 Questions) -----
                CreateQuestion("What does HTML stand for?",
                    ("Hyper Text Markup Language", true), ("High Text Markup Language", false),
                    ("Hyper Transfer Markup Language", false), ("Home Tool Markup Language", false)),

                CreateQuestion("What does CSS stand for?",
                    ("Cascading Style Sheets", true), ("Computer Style Sheets", false),
                    ("Creative Style Sheets", false), ("Colorful Style Sheets", false)),

                CreateQuestion("What is REST?",
                    ("Architectural style for APIs", true), ("Database type", false),
                    ("Programming language", false), ("Server type", false)),

                CreateQuestion("What is JSON?",
                    ("JavaScript Object Notation", true), ("Java Object Notation", false),
                    ("JavaScript Oriented Notation", false), ("JSON Object Notation", false)),

                CreateQuestion("What is the default HTTP method for form submission?",
                    ("GET", true), ("POST", false),
                    ("PUT", false), ("DELETE", false)),

                CreateQuestion("What does HTTP status code 200 mean?",
                    ("OK (Success)", true), ("Not Found", false),
                    ("Server Error", false), ("Bad Request", false)),

                CreateQuestion("What does HTTP 404 mean?",
                    ("Not Found", true), ("OK", false),
                    ("Unauthorized", false), ("Forbidden", false)),

                CreateQuestion("What is JWT?",
                    ("JSON Web Token", true), ("JavaScript Web Tool", false),
                    ("Java Web Token", false), ("JSON Web Tool", false)),

                CreateQuestion("What is CORS?",
                    ("Cross-Origin Resource Sharing", true), ("Cross-Origin Request Security", false),
                    ("Cross-Origin Response System", false), ("Cross-Origin Resource Security", false)),

                CreateQuestion("What is the difference between PUT and PATCH?",
                    ("PUT replaces entire resource, PATCH partially updates", true), ("They are the same", false),
                    ("PATCH replaces entire resource", false), ("PUT is for creation only", false)),

                CreateQuestion("What is a Cookie?",
                    ("Small data stored by browser", true), ("Session data on server", false),
                    ("Cache file", false), ("HTML element", false)),

                CreateQuestion("What is Local Storage?",
                    ("Persistent client-side storage", true), ("Server-side storage", false),
                    ("Database", false), ("Session-only storage", false)),

                CreateQuestion("What is an API Gateway?",
                    ("Entry point for API requests", true), ("Database for APIs", false),
                    ("Authentication service", false), ("Load balancer only", false)),

                CreateQuestion("What is GraphQL?",
                    ("Query language for APIs", true), ("Database system", false),
                    ("Frontend framework", false), ("Authentication protocol", false)),

                CreateQuestion("What does WebSocket provide?",
                    ("Full-duplex communication", true), ("HTTP-based communication", false),
                    ("File transfer", false), ("Database connection", false)),

                // ----- Git & Version Control (10 Questions) -----
                CreateQuestion("What command creates a new Git repository?",
                    ("git init", true), ("git start", false),
                    ("git new", false), ("git create", false)),

                CreateQuestion("What does 'git commit' do?",
                    ("Saves changes to local repository", true), ("Pushes to remote", false),
                    ("Stages changes", false), ("Creates branch", false)),

                CreateQuestion("What is a 'branch' in Git?",
                    ("Independent line of development", true), ("Copy of repository", false),
                    ("Tag", false), ("Commit", false)),

                CreateQuestion("What does 'git merge' do?",
                    ("Combines branches", true), ("Deletes branch", false),
                    ("Creates branch", false), ("Switches branch", false)),

                CreateQuestion("What is 'origin'?",
                    ("Default name for remote repository", true), ("Branch name", false),
                    ("Commit hash", false), ("Tag name", false)),

                CreateQuestion("What does 'git pull' do?",
                    ("Fetch and merge from remote", true), ("Push changes", false),
                    ("Create branch", false), ("Delete remote", false)),

                CreateQuestion("What is a 'merge conflict'?",
                    ("Conflicting changes in same file", true), ("Merge error", false),
                    ("Git bug", false), ("Network issue", false)),

                CreateQuestion("What does 'git stash' do?",
                    ("Temporarily saves uncommitted changes", true), ("Deletes changes", false),
                    ("Commits changes", false), ("Pushes to remote", false)),

                CreateQuestion("What is GitHub?",
                    ("Git repository hosting service", true), ("Git tool", false),
                    ("Programming language", false), ("Database", false)),

                CreateQuestion("What does 'git rebase' do?",
                    ("Reapplies commits on top of another base", true), ("Deletes commits", false),
                    ("Merges branches", false), ("Creates new branch", false)),

                // ----- Software Architecture & Design Patterns (10 Questions) -----
                CreateQuestion("What is MVC?",
                    ("Model-View-Controller", true), ("Model-View-Command", false),
                    ("Multiple-View-Controller", false), ("Model-View-Code", false)),

                CreateQuestion("What is Singleton pattern?",
                    ("Single instance class", true), ("Single method class", false),
                    ("Single responsibility", false), ("Single interface", false)),

                CreateQuestion("What does SOLID stand for?",
                    ("Single responsibility, Open-closed, Liskov, Interface segregation, Dependency inversion", true),
                    ("Simple, Open, Linked, Integrated, Developed", false),
                    ("Standard, Object-oriented, Language, Integrated, Design", false),
                    ("System, Object, Logic, Interface, Data", false)),

                CreateQuestion("What is Dependency Inversion Principle?",
                    ("Depend on abstractions, not concretions", true), ("Invert dependencies", false),
                    ("Remove dependencies", false), ("Add more dependencies", false)),

                CreateQuestion("What is Clean Architecture?",
                    ("Separation of concerns with independent layers", true), ("Clean code only", false),
                    ("No dependencies", false), ("Single layer", false)),

                CreateQuestion("What is CQRS?",
                    ("Command Query Responsibility Segregation", true), ("Create Query Response System", false),
                    ("Command Queue Response Service", false), ("Complete Query Response Segregation", false)),

                CreateQuestion("What is Repository Pattern?",
                    ("Mediates between domain and data mapping", true), ("Database backup", false),
                    ("Code repository", false), ("Version control", false)),

                CreateQuestion("What is Microservices architecture?",
                    ("Small independent services", true), ("Single monolithic app", false),
                    ("Database per service", false), ("API Gateway only", false)),

                CreateQuestion("What is Event-Driven Architecture?",
                    ("System reacts to events", true), ("Synchronous only", false),
                    ("No events", false), ("Batch processing", false)),

                CreateQuestion("What is TDD?",
                    ("Test-Driven Development", true), ("Test Driven Design", false),
                    ("Test Deployment Development", false), ("Technical Design Document", false)),

                // ----- DevOps & Cloud (5 Questions) -----
                CreateQuestion("What is Docker?",
                    ("Containerization platform", true), ("Virtual machine", false),
                    ("Programming language", false), ("Database", false)),

                CreateQuestion("What is CI/CD?",
                    ("Continuous Integration/Continuous Delivery", true), ("Code Integration/Code Deployment", false),
                    ("Computer Interface/Computer Design", false), ("Continuous Interface/Continuous Design", false)),

                CreateQuestion("What is Kubernetes?",
                    ("Container orchestration platform", true), ("Container runtime", false),
                    ("Cloud provider", false), ("Database", false)),

                CreateQuestion("What does AWS stand for?",
                    ("Amazon Web Services", true), ("Advanced Web Services", false),
                    ("Automated Web System", false), ("Application Web Server", false)),

                CreateQuestion("What is Infrastructure as Code?",
                    ("Managing infrastructure through code", true), ("Code in infrastructure", false),
                    ("Cloud only", false), ("Manual configuration", false)),
            };

            await context.Questions.AddRangeAsync(questions);
            await context.SaveChangesAsync();
        }

        private static Question CreateQuestion(
            string text,
            params (string Text, bool IsCorrect)[] options) {

            var question = new Question
            {
                Text = text,
                Type = QuestionType.MultipleChoice,
                IsActive = true,
                Difficulty = Difficulty.Medium,
                Options = new List<QuestionOption>()
            };

            foreach (var (optText, isCorrect) in options) {
                question.Options.Add(new QuestionOption
                {
                    Text = optText,
                    IsCorrect = isCorrect
                });
            }

            return question;
        }
    }
}