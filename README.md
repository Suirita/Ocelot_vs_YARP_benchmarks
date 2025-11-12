## Instructions:

1. Install k6 using the following command:

```
npm install k6 -g
```

2. Run the following command to start the APIs in a separate powershell terminal:

```
powershell -ExecutionPolicy Bypass -File .\Start.ps1
```

3. Run the following command to start the load test:

YARP Test:
```
cd Test
k6 run YARP_test.js
```

Ocelot Test:
```
cd Test
k6 run Ocelot_test.js
```
