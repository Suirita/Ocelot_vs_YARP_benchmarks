import http from 'k6/http';
import { check } from 'k6';

export const options = {
 stages: [
   { duration: '10s', target: 20 },
   { duration: '50s', target: 20 },
 ]
};

export default function () {
  const ocelot = "http://localhost:5004/api/a/data";

  const ocelotRes = http.get(ocelot);
  check(ocelotRes, { "response code was 200": (r) => r.status === 200 });
}
