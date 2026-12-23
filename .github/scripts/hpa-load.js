// Teste de carga para validar o HPA do autogarage-api-deployment.
// Uso: k6 run .github/scripts/hpa-load.js
//      k6 run -e BASE_URL=http://<IP-do-service> .github/scripts/hpa-load.js

import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://34.176.209.34';

export const options = {
  stages: [
    { duration: '30s', target: 10 }, // aquecimento
    { duration: '2m', target: 30 },  // carga sustentada
    { duration: '1m', target: 30 },  // mantém a carga
    { duration: '30s', target: 0 },  // reduz
  ],
  thresholds: {
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<2000'],
  },
};

export default function () {
  // Endpoint anônimo que consulta o banco, para gastar CPU de verdade.
  const res = http.get(`${BASE_URL}/public/service-orders?document=52998224725`);
  check(res, { 'status 200': (r) => r.status === 200 });
  sleep(0.1);
}
