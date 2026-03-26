Each class serves one purpose. 
We have classes such as Device, User, Rental and appropriate Services.

Services use the appropriate classes they serve, but they are not heavily dependent on them because they download
references to objects instead of creating them.

The User class is open to extension because we can create new classes that inherit more specialized ones.
