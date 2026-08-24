# IrongridC2System

### Running Instructions

1. Run in the Main folder
2. ```Shell
   docker compose up -d
   ```
3. Wait 10 Seconds.
4. Run the Command.
5. ```Shell
   docker exec -i db mysql -uroot -proot ironGridDb < seed_database.sql
   ```
6. Run the Program.cs in "**IronGridProducer"** folder.
7. Wait 10 Seconds.
8. Run the Program.cs in "**IronGridConsumer"** folder.
9. Wait 10 Seconds.
10. Run Program.cs in **"AssetsApi"** folder.
11. Press on the given URL in the Terminal & add to the URL /swagger.


### Basic Information

#### MySql:

Server: localhost

Port: 3377

DatabaseName: `ironGridDb`

User: root

Password: root
