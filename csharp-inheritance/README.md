## Inheritance

Learning objectives covered in this project:

- What inheritance is and how to use it in C#
- How to check an object's type with `is` and reflection
- How to check if a class is a subclass of another class
- How to list an object's properties and methods with reflection
- What base and derived classes are
- How to use `virtual`, `override` and `new` on methods
- What the Liskov substitution principle is

## Requirements

- Editor: Visual Studio Code
- Compiled on Ubuntu 14.04 LTS using `dotnet` (target framework `net7.0`)
- Namespaces are omitted
- Public classes and members have XML documentation; private members are documented without XML tags

## Tasks

| Task | Folder | Description |
| --- | --- | --- |
| 0. This is one of these | `0-is` | `Obj.IsOfTypeInt` returns whether an object is an `int` |
| 1. For instance | `1-instance` | `Obj.IsInstanceOfArray` returns whether an object is or inherits from `Array` |
| 2. Only subclass | `2-subclass` | `Obj.IsOnlyASubclass` returns whether a type strictly inherits from another |
| 3. Type | `3-type_get` | `Obj.Print` prints an object's property and method names |
| 4. It's not a lesson in classes and inheritance without a Dog | `4-inherit` | Empty `Dog` class inheriting from empty `Animal` |
| 5. Basic shapes | `5-shape` | `Shape` with a virtual `Area()` that throws `NotImplementedException` |
| 6. Rectangle | `6-shape` | `Rectangle : Shape` with validated `Width` and `Height` |
| 7. Full rectangle | `7-shape` | `Rectangle` with `Area()` and `ToString()` |
| 8. Square #1 | `8-shape` | `Square : Rectangle` with validated `Size` |
| 9. Square #2 | `9-shape` | `Square` with `ToString()` that reuses `Rectangle.Area()` |
| 10. Liskov | - | Blog post on why `Square : Rectangle` violates the Liskov substitution principle |
