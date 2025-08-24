The task was next:

"Banking Solution 
You are tasked with building a simple REST API for a banking application. The API should allow users to perform 
basic banking operations such as creating accounts, making deposits, and transferring funds. 
Requirements 
1. Account Management 
Implement the following operations related to user accounts: 
●  Create a new account with an initial balance. 
●  Get account details by account number. 
●  List all accounts. 
2. Account Transactions 
Implement the following operations related to account transactions: 
●  Deposit funds into an account. 
●  Withdraw funds from an account. 
●  Transfer funds between two accounts. 
3. REST Endpoints 
Create RESTful endpoints to expose the functionality of both the Account Management. 
4. Technology Stack 
●  Language: C# 
●  You can choose other technologies and frameworks as you see fit. 
5. Quality 
Your code should be covered with automated tests. 
6. Submission 
The result of your assignment should be stored in the Git repository along with instructions on how to set up and run 
your application locally. Additionally, you can add documentation briefly explaining your tech stack and design 
choices. 
Good luck with your assignment! "

I tried to do this with 3 tier architecture thinking that it would be overshoot for test task but then I though that last time I created clean architecure was in january. So I decided to refresh my memory. Plus - it would be more open to tests. 

Though I did not cover it for 100% I still tried to cover some areas and add integration tests. During Integration tests I met the same problem with factory as it was in january with other project - Program should be declared in Program.cs file separately for tests to see it.

Maybe this is really overshoot for test project but I wanted to create good impression and refresh my skills. That's a good thing - that I did not decide to create microservices XD. But that would be overshoot over overshoot.

Also after I ended - I refactored it a bit with resharper. Hope that's ok.

Looking forward to hear your verdict. If you will have any questions about my implementation - feel free to reach out.
