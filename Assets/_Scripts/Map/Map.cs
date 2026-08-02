using UnityEngine;
using System.Collections.Generic;

public class Map : MonoBehaviour
{
    private RoomType[,] mapGrid = new RoomType[10, 10];
    private int roomTypeCount = System.Enum.GetValues(typeof(RoomType)).Length;
    private bool[,] visited = new bool[10, 10];//重複を防ぐため。チェックし終わってたらtrue
    private Queue<Vector2Int> queue = new Queue<Vector2Int>();
    private int[] dx = { 0, 0, 1, -1 };
    private int[] dy = { 1, -1, 0, 0, };

    public GameObject tilePrehab;
    public int tileSize = 40;

    void Start()
    {
        for (int i = 0; i < mapGrid.GetLength(0); i++)
            for (int j = 0; j < mapGrid.GetLength(1); j++)
                mapGrid[i, j] = RoomType.Nothing;
        mapGrid[mapGrid.GetLength(0) / 2, mapGrid.GetLength(1) / 2] = RoomType.Spawn;
        visited[mapGrid.GetLength(0) / 2, mapGrid.GetLength(1) / 2] = true;
        queue.Enqueue(new Vector2Int(mapGrid.GetLength(1) / 2, mapGrid.GetLength(0) / 2));
        Instantiate(tilePrehab,new Vector3(mapGrid.GetLength(1) / 2*tileSize, mapGrid.GetLength(0) / 2*tileSize,0),Quaternion.identity);
        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            int direction = 4;

            for (int n = 0; n < 4; n++)
            {
                int gx = current.x + dx[n];
                int gy = current.y + dy[n];

                if (gx >= 0 && gy >= 0 &&
                    gx < mapGrid.GetLength(1) &&
                    gy < mapGrid.GetLength(0)
                    )
                {

                    if (visited[gy, gx] == false)
                    {
                        visited[gy, gx] = true;
                        if (Random.Range(0, 10) >= 3)
                        {
                            mapGrid[gy, gx] = (RoomType)Random.Range(1, roomTypeCount - 1);
                            GameObject newTile = Instantiate(tilePrehab, new Vector3(gx * tileSize, gy * tileSize, 0), Quaternion.identity);
                            Room room = newTile.GetComponent<Room>();
                            room.gridX = gx;
                            room.gridY = gy;
                            room.roomType = mapGrid[gy, gx];
                            direction--;
                            queue.Enqueue(new Vector2Int(gx, gy));
                        }
                    }
                }
            }
            if (direction == 4)
            {
                int[] candiate = new int[4];
                int candiateCount = 0;
                for (int n = 0; n < 4; n++)
                {
                    int gx = current.x + dx[n];
                    int gy = current.y + dy[n];
                    if (gx >= 0 && gy >= 0 &&
                    gx < mapGrid.GetLength(1) &&
                    gy < mapGrid.GetLength(0)
                    )
                    {

                        if (visited[gy, gx] == false)
                        {
                            candiate[candiateCount] = n;
                            candiateCount++;
                        }
                    }
                }
                if (candiateCount > 0)
                {
                    int chosen = candiate[Random.Range(0, candiateCount)];
                    int gx = current.x + dx[chosen];
                    int gy = current.y + dy[chosen];
                    visited[gy, gx] = true;
                    mapGrid[gy, gx] = (RoomType)Random.Range(1, roomTypeCount - 1);
                    GameObject newTile = Instantiate(tilePrehab, new Vector3(gx * tileSize, gy * tileSize, 0), Quaternion.identity);
                    Room room = newTile.GetComponent<Room>();
                    room.gridX = gx;
                    room.gridY = gy;
                    room.roomType = mapGrid[gy, gx];
                    queue.Enqueue(new Vector2Int(gx, gy));
                }
            }
        }
    }



    // Update is called once per frame
    void Update()
    {

    }
}
