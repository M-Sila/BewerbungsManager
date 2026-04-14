import { setBaseUrl } from "@workspace/api-client-react";

const BASE_PATH = import.meta.env.BASE_URL ?? "/";
const API_URL = `${window.location.origin}${BASE_PATH.endsWith("/") ? BASE_PATH.slice(0, -1) : BASE_PATH}`;

setBaseUrl(API_URL);

export { API_URL };
