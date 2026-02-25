//Q1
//a) Composition University owns Departments
//the Department’s life depends completely on the University

//b) Association Driver uses a Car but doesn’t own it
//they are connected but not strongly dependent on each other.

//c) Inheritance Dog is an Animal
//Dog can use all the properties and behaviors of Animal

//d) Aggregation Team has Players
//A Team has Players but the Players can still exist without the Team.

//e) Dependency Method takes Logger parameter and uses it only inside
//The class does not own the Logger it just uses it when needed.

//Q2
/*a) protected
    Can use inside the same class 
    Can use in child classes  )
    Cannot use from outside with an object*/

/*b) protected internal :
    In the same assembly 
    anywhere In a child class  

    private protected :
    In a child class  
    In the same assembly */

/*c) Sealed class -> No one can inherit from it.
Sealed method -> stop child classes from overriding it again.*/

//d) Yes we can , sealed only stops inheritance it doesn’t stop making objects.

// Sealed because we don't want anyone to inherit and change how the projector works.
