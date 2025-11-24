// Program.cs
class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 999.99);
        Smartphone phone = new Smartphone("Samsung", 699.99);

        store.AddDevice(laptop);
        store.AddDevice(phone);

        store.ShowAllDeviceDetails();
    }
}