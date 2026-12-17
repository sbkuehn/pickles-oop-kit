// Step 1: Types. The int box only accepts whole numbers.
// Expected: error CS0029: Cannot implicitly convert type 'string' to 'int'

int nope = "Pickles";
Console.WriteLine(nope);
