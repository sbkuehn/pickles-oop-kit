// Lab 12: contracts. They say WHAT, never HOW.
public interface IPet
{
    void Play();                      // claim IPet and you owe a Play() method
}

public interface IGuardDog
{
    void AlertOnMailCarrier();        // a second contract a class can sign too
}
