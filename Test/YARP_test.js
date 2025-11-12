import http from 'k6/http';
import { check } from 'k6';

export const options = {
 stages: [
   { duration: '10s', target: 20 },
   { duration: '50s', target: 20 },
 ]
};

export default function () {
  const yarp = "http://localhost:5003/api/a/data";

  const yarpRes = http.get(yarp);
  check(yarpRes, { "response code was 200": (r) => r.status === 200 });
}
