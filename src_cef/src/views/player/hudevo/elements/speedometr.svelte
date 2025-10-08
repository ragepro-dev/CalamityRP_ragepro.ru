<script>
    import { translateText } from 'lang'

    import { fly } from 'svelte/transition';
    import { inVehicle, isInputToggled } from 'store/hud'
    import keys from 'store/keys'
    import keysName from 'json/keys.js'

    let speed = 10;
    let rpm = 0;
    let maxSpeed = 100;
    let fuel = 0;

    let speedDeg = 0;
    let fuelDeg = 0;

    let speedometerTest;
    let fuelTest;

    const GetCircle = (element, r, maxWidth = 160) => {
        if (!element) return r;
        element = element.getBoundingClientRect();
        return r / 100 * (element.width * 100 / maxWidth);
    }

    let FuelProcent = 0;
    const maxFuel = 500;



    window.vehicleState = {}

    window.vehicleState.speed = (value) => {
        speed = value;
        //speedDeg = !(speed > maxSpeed) ? (speed * 185 / maxSpeed) : (maxSpeed * 185 / maxSpeed);
    }

    window.vehicleState.rpm = (value) => {
        rpm = value;
        //speedDeg = !(speed > maxSpeed) ? (speed * 185 / maxSpeed) : (maxSpeed * 185 / maxSpeed);
    }

    window.vehicleState.maxSpeed = (value) => {
        maxSpeed = value * 1.15;
        //speedDeg = !(speed > maxSpeed) ? (speed * 185 / maxSpeed) : (maxSpeed * 185 / maxSpeed);
    }

    window.vehicleState.fuel = (value) => {
        fuel = value;
        //fuelDeg = !(fuel > maxFuel) ? (fuel * 62 / maxFuel) : (maxFuel * 62 / maxFuel);
        FuelProcent = value;
    }

    // Simple color interpolator for Speed.
    const InterpolateColor = (start, end, steps, count) => {
        var
            s = start,
            e = end,
            final = s + (((e - s) / steps) * count);
        return Math.floor(final);
    }

    const Color = (_r, _g, _b) => {
        return {
            r: _r,
            g: _g,
            b: _b
        };
    }

    const getSpeedColor = (value, max) => {
        let speed_percent = Math.floor(value / max * 100);
        if(speed_percent > 100) speed_percent = 100;

        let
            start = Color(255, 255, 255),
            end = Color(225, 228, 66);
    
        if (speed_percent > 50) {
            speed_percent = speed_percent % 51;
            start = Color(225, 228, 66);
            end = Color(228, 66, 66);
        }

        const start_colors = start;
        const end_colors = end;
        
        const 
            r = InterpolateColor(start_colors.r, end_colors.r, 50, speed_percent),
            g = InterpolateColor(start_colors.g, end_colors.g, 50, speed_percent),
            b = InterpolateColor(start_colors.b, end_colors.b, 50, speed_percent);

        return `rgb(${r}, ${g}, ${b})`;          
    }

    let autoPilot = false;
    window.vehicleState.autoPilot = (value) => autoPilot = value;

    let belt = false;
    window.vehicleState.belt = (value) => belt = value;

    let cruiseControl = false;
    window.vehicleState.cruiseControl = (value) => cruiseControl = value;

    let rightIL = false;
    window.vehicleState.rightIL = (value) => rightIL = value;

    let leftIL = false;
    window.vehicleState.leftIL = (value) => leftIL = value;

    let doors = false;
    window.vehicleState.doors = (value) => doors = value;

    let engine = false;
    window.vehicleState.engine = (value) => engine = value;

    let isToggledVehicleHud = true;
    window.vehicleState.isToggledVehicleHud = (value) => isToggledVehicleHud = value;


</script>
{#if $inVehicle && isToggledVehicleHud}
<div class="speedometr">
    <div class="topspeed">
        <div class="rpmblock">
            <div class="text">
                <p>4</p>
            </div>
            <div class="rpmbg {rpm >485 ? `act` : ``}">
                <svg xmlns="http://www.w3.org/2000/svg" width="49" height="12" viewBox="0 0 49 12" fill="none">
                    <path d="M8.48772 0.290283H48.7718L40.715 11.3684H16.5445H0.430908L8.48772 0.290283Z"></path>
                </svg>
            </div>
        </div>
        <div class="rpmblock">
            <div class="text">
                <p>5</p>
            </div>
            <div class="rpmbg {rpm >627 ? `act` : ``}">
                <svg xmlns="http://www.w3.org/2000/svg" width="49" height="12" viewBox="0 0 49 12" fill="none">
                <path d="M8.48772 0.290283H48.7718L40.715 11.3684H16.5445H0.430908L8.48772 0.290283Z"></path>
                </svg>
            </div>
        </div>
        <div class="rpmblock">
            <div class="text">
                <p>6</p>
            </div>
            <div class="rpmbg {rpm >769 ? `act` : ``}">
                <svg xmlns="http://www.w3.org/2000/svg" width="49" height="12" viewBox="0 0 49 12" fill="none">
                    <path d="M8.48772 0.290283H48.7718L40.715 11.3684H16.5445H0.430908L8.48772 0.290283Z"></path>
                </svg>
            </div>
        </div>
        <div class="rpmblock">
            <div class="text">
                <p style="color: #00BBFF;">7</p>
            </div>
            <div class="rpmbg {rpm >800 ? `act1` : ``}">
                <svg xmlns="http://www.w3.org/2000/svg" width="49" height="12" viewBox="0 0 49 12" fill="none">
                    <path d="M8.48772 0.290283H48.7718L40.715 11.3684H16.5445H0.430908L8.48772 0.290283Z"></path>
                </svg>
            </div>
        </div>
        <div class="rpmblock">
            <div class="text">
                <p style="color: #00BBFF;">8</p>
                <p style="color: #00BBFF;">9</p>
            </div>
            <div class="rpmbg {rpm >910 ? `act1` : ``}">
                <svg xmlns="http://www.w3.org/2000/svg" width="49" height="12" viewBox="0 0 49 12" fill="none">
                    <path d="M8.48772 0.290283H48.7718L40.715 11.3684H16.5445H0.430908L8.48772 0.290283Z"></path>
                </svg>
            </div>
        </div>
    </div>
    <div class="bottomspeed">
        <div class="left">
            <div class="rpmblock">
                <div class="text">
                    <p>3</p>
                    <p> </p>
                </div>
                <div class="rpmbg {rpm >343 ? `act` : ``}">
                    <svg width="37" height="28" viewBox="0 0 37 28" fill="none" xmlns="http://www.w3.org/2000/svg">
                        <path d="M20.4135 0.403931H36.5271L16.3851 27.5957H0.271484L20.4135 0.403931Z"></path>
                    </svg>
                </div>
            </div>
            <div class="rpmblock">
                <div class="text">
                    <p>2</p>
                    <p>1</p>
                </div>
                <div class="rpmbg {rpm >201 ? `act` : ``}">
                    <svg width="37" height="28" viewBox="0 0 37 28" fill="none" xmlns="http://www.w3.org/2000/svg" style="">
                        <path d="M20.4135 0.403931H36.5271L16.3851 27.5957H0.271484L20.4135 0.403931Z"></path>
                    </svg>
                </div>
            </div>
        </div>
        <div class="right">
            <div class="bgspeedr">
                <svg width="278" height="73" viewBox="0 0 273 73" fill="none" xmlns="http://www.w3.org/2000/svg">
                    <path d="M0.256104 71.83H14.3555L51.6183 19.4607H167.435" stroke="white" stroke-opacity="0.1" stroke-width="2.0142"/>
                    <g filter="url(#filter0_d_7_275)">
                    <path d="M172.473 15.4323H257.07L252.034 23.4891H167.438L172.473 15.4323Z" fill="#00BBFF"/>
                    </g>
                    <defs>
                    <filter id="filter0_d_7_275" x="152.438" y="0.432251" width="119.632" height="38.0568" filterUnits="userSpaceOnUse" color-interpolation-filters="sRGB">
                    <feFlood flood-opacity="0" result="BackgroundImageFix"/>
                    <feColorhuy in="SourceAlpha" type="huy" values="0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 127 0" result="hardAlpha"/>
                    <feOffset/>
                    <feGaussianBlur stdDeviation="7.5"/>
                    <feComposite in2="hardAlpha" operator="out"/>
                    <feColorhuy type="huy" values="0 0 0 0 1 0 0 0 0 0.207843 0 0 0 0 0.207843 0 0 0 1 0"/>
                    <feBlend mode="normal" in2="BackgroundImageFix" result="effect1_dropShadow_7_275"/>
                    <feBlend mode="normal" in="SourceGraphic" in2="effect1_dropShadow_7_275" result="shape"/>
                    </filter>
                    </defs>
                </svg>                    
            </div>
            <div class="infospeedr">
                <div class="speedd">
                    <p>{speed <10 ? `00` : ``}{speed <100 && speed > 9 ? `0` : ``}<b>{speed}</b></p>
                    <span>KM/H</span>
                </div>
                <div class="speedin">
                    <div class="speedfuel">
                        <div class="fuelo">
                            <svg width="12" height="12" viewBox="0 0 12 12" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_25_723)">
                                    <path d="M0.986656 2.82L0.976656 2.81L3.46 0.333344L4.16666 1.04L2.76 2.44666C3.38666 2.68666 3.83334 3.29 3.83334 4C3.83334 4.92 3.08669 5.66666 2.16669 5.66666C1.93003 5.66666 1.70334 5.61666 1.50003 5.52666V10.3333C1.5 10.7 1.8 11 2.16666 11C2.53331 11 2.83331 10.7 2.83331 10.3333V7.33334C2.83331 6.59669 3.42997 6 4.16666 6H4.83331V1.33334C4.83334 0.596656 5.43 0 6.16666 0H10.1667C10.9033 0 11.5 0.596656 11.5 1.33334V12H4.83334V7H3.83334V10.3333C3.83334 11.2533 3.08669 12 2.16669 12C1.24669 12 0.500031 11.2533 0.500031 10.3333V4C0.5 3.54 0.686656 3.12334 0.986656 2.82ZM6.16666 4.66666H10.1667V1.33334H6.16666V4.66666ZM2.16666 4.66666C2.53331 4.66666 2.83331 4.36666 2.83331 4C2.83331 3.63334 2.53331 3.33334 2.16666 3.33334C1.8 3.33334 1.5 3.63334 1.5 4C1.5 4.36666 1.8 4.66666 2.16666 4.66666Z" fill="white"></path>
                                </g>
                                <defs>
                                    <clipPath id="clip0_25_723">
                                        <rect width="12" height="12" fill="white" transform="huy(-1 0 0 1 12 0)"></rect>
                                    </clipPath>
                                </defs>
                            </svg>
                            <p>{fuel}L</p>
                        </div>
                        <div class="fuelbar">
                            <div class="bgbar {fuel >15 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >30 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >45 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >60 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >75 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >90 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >105 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                            <div class="bgbar {fuel >115 ? `act` : ``}">
                                <svg xmlns="http://www.w3.org/2000/svg" width="16" height="14" viewBox="0 0 16 14" fill="none">
                                    <path d="M8.59602 0.0759277H15.115L6.64033 13.1139H0.121338L8.59602 0.0759277Z"></path>
                                </svg>
                            </div>
                        </div>
                    </div>
                    <div class="speedico">
                        <div class="engico" class:act={engine}>
                            <svg width="16" height="11" viewBox="0 0 16 11" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <path d="M13.6562 2.8125C13.3974 2.8125 13.1875 3.02238 13.1875 3.28125V3.75H12.25V3.28125C12.25 3.02238 12.0401 2.8125 11.7812 2.8125H11.0379L10.2377 2.01228C10.1498 1.92438 10.0306 1.875 9.90625 1.875H9.4375V0.9375H9.90625C10.1651 0.9375 10.375 0.727625 10.375 0.46875C10.375 0.209875 10.1651 0 9.90625 0H5.15625C4.89738 0 4.6875 0.209875 4.6875 0.46875C4.6875 0.727625 4.89738 0.9375 5.15625 0.9375H5.625V1.875H5.15625C5.03191 1.875 4.91272 1.92438 4.82481 2.01228L4.02459 2.8125H2.34375C2.08488 2.8125 1.875 3.02238 1.875 3.28125V5.15625H0.9375V3.28125C0.9375 3.02238 0.727625 2.8125 0.46875 2.8125C0.209875 2.8125 0 3.02238 0 3.28125V7.96875C0 8.22762 0.209875 8.4375 0.46875 8.4375C0.727625 8.4375 0.9375 8.22762 0.9375 7.96875V6.09375H1.875V7.96875C1.875 8.22762 2.08488 8.4375 2.34375 8.4375H4.02459L5.76231 10.1752C5.85022 10.2631 5.96941 10.3125 6.09375 10.3125H10.8438C11.0213 10.3125 11.1836 10.2122 11.263 10.0534L12.071 8.4375H13.1875V8.90625C13.1875 9.16512 13.3974 9.375 13.6562 9.375C14.9486 9.375 16 8.32359 16 7.03125V5.15625C16 3.86391 14.9486 2.8125 13.6562 2.8125ZM3.75 7.5H2.8125V3.75H3.75V7.5ZM6.5625 0.9375H8.5V1.875H6.5625V0.9375ZM11.3125 7.85809L10.554 9.375H6.28791L4.6875 7.77459V3.47541L5.35041 2.8125C5.54106 2.8125 9.54397 2.8125 9.71206 2.8125L10.5123 3.61272C10.6002 3.70062 10.7194 3.75 10.8438 3.75H11.3125C11.3125 3.94166 11.3125 7.70553 11.3125 7.85809ZM13.1875 7.5H12.25V4.6875H13.1875V7.5ZM15.0625 7.03125C15.0625 7.64237 14.6707 8.16372 14.125 8.35719C14.125 8.028 14.125 3.95444 14.125 3.83034C14.6707 4.02381 15.0625 4.54513 15.0625 5.15628V7.03125Z"></path>
                            </svg>
                        </div>
                        <div class="doorico" class:act={!doors}>
                            <svg width="15" height="14" viewBox="0 0 15 14" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <path d="M6.62821 10.8971L8.86344 10.8971L6.72937 13.0541C6.62229 13.1623 6.56879 13.3041 6.56879 13.4459C6.56879 13.5877 6.62229 13.7295 6.72937 13.8377C6.94344 14.0541 7.29053 14.0541 7.50453 13.8377L10.4139 10.8971L10.7442 10.8971L13.3665 10.8971C14.2672 10.8971 15 10.1018 15 9.12421L15 4.87579C15 3.89824 14.2672 3.10285 13.3665 3.10285L10.7442 3.10285L10.4139 3.10285L7.50453 0.162279C7.29046 -0.0540935 6.94337 -0.0540935 6.72937 0.162279C6.62237 0.270503 6.56879 0.412338 6.56879 0.554099C6.56879 0.695861 6.62229 0.837696 6.72937 0.94592L8.86344 3.10285L6.62814 3.10285L3.71868 0.162279C3.50461 -0.0540937 3.15752 -0.0540938 2.94345 0.162353C2.83637 0.270502 2.78287 0.412338 2.78287 0.554099C2.78287 0.695861 2.83637 0.837696 2.94345 0.945919L5.07759 3.10285L3.25187 3.10285L1.6335 3.10285C0.732773 3.10285 3.82864e-07 3.89824 3.40134e-07 4.87579L1.5443e-07 9.1242C1.117e-07 10.1018 0.732773 10.8971 1.6335 10.8971L3.25195 10.8971L5.07767 10.8971L2.94352 13.0541C2.83644 13.1623 2.78294 13.3041 2.78294 13.4459C2.78294 13.5877 2.83644 13.7295 2.94352 13.8376C3.15759 14.0541 3.50461 14.0541 3.71875 13.8377L6.62821 10.8971ZM6.40091 9.78906L3.8001 9.78906L3.8001 4.21094L6.40091 4.21094C6.40106 4.21094 6.40113 4.21094 6.40128 4.21094L10.1865 4.21094C10.1867 4.21094 10.187 4.21094 10.1872 4.21094L10.196 4.21094L10.196 9.78906L10.1872 9.78906C10.187 9.78906 10.1867 9.78906 10.1865 9.78906L6.40128 9.78906C6.4012 9.78906 6.40106 9.78906 6.40091 9.78906ZM13.9037 4.87579L13.9037 9.12421C13.9037 9.48463 13.6577 9.78906 13.3665 9.78906L11.2924 9.78906L11.2924 4.21094L13.3665 4.21094C13.6577 4.21094 13.9037 4.51537 13.9037 4.87579ZM1.09646 9.1242L1.09646 4.87579C1.09646 4.51537 1.34247 4.21094 1.63365 4.21094L2.70379 4.21094L2.70379 9.78906L1.63357 9.78906C1.34239 9.78906 1.09646 9.48463 1.09646 9.1242Z"></path>
                            </svg>
                        </div>
                        <div class="lightico act">
                            <svg width="15" height="11" viewBox="0 0 15 11" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <path d="M9.60938 7.66183H15V8.78487H9.4249C9.49265 8.43984 9.55627 8.06334 9.60938 7.66183ZM9.75586 5.5C9.75586 5.68962 9.7522 5.87683 9.74556 6.06152H15V4.93848H9.74556C9.7522 5.12306 9.75586 5.31038 9.75586 5.5ZM9.40819 2.13091C9.47731 2.47462 9.54288 2.85123 9.59805 3.25394H15V2.13091H9.40819ZM7.73827 10.6004C7.77283 10.5068 8.58398 8.27654 8.58398 5.5C8.58398 2.72346 7.77283 0.493081 7.73827 0.399531L7.59087 0L7.14958 0.026321C7.07817 0.0305982 5.38078 0.138405 3.65925 0.830538C1.26537 1.79279 0 3.40748 0 5.5C0 7.59241 1.26537 9.2071 3.65925 10.1695C5.38078 10.8615 7.07806 10.9694 7.14947 10.9737L7.59087 11L7.73827 10.6004ZM7.41211 5.5C7.41211 7.40093 6.99211 9.05882 6.76907 9.80535C6.18725 9.73012 5.1289 9.5462 4.08783 9.12397C2.15298 8.33894 1.17188 7.11973 1.17188 5.5C1.17188 3.88027 2.15298 2.66095 4.08783 1.87603C5.12924 1.45358 6.18805 1.26966 6.76952 1.19454C6.9928 1.93942 7.41211 3.59282 7.41211 5.5Z"></path>
                            </svg>
                        </div>
                        <div class="remico" class:act={belt}>
                            <svg width="15" height="15" viewBox="0 0 15 15" fill="none" xmlns="http://www.w3.org/2000/svg">
                                <g clip-path="url(#clip0_195_32)">
                                    <path d="M5.53339 2.59157L3.03335 0.0915303C2.91147 -0.0303473 2.71333 -0.0303473 2.59145 0.0915303C2.46957 0.213408 2.46957 0.411547 2.59145 0.533424L4.87089 2.81221L2.81271 4.87039L0.533302 2.59157C0.411425 2.4697 0.213286 2.4697 0.0914082 2.59157C-0.0304694 2.71345 -0.0304694 2.91159 0.0914082 3.03347L2.59145 5.53351C2.65271 5.59413 2.7327 5.62477 2.81271 5.62477C2.89272 5.62477 2.9727 5.59416 3.03335 5.53351L5.53339 3.03347C5.65527 2.91159 5.65527 2.71345 5.53339 2.59157Z"></path>
                                    <path d="M7.59139 3.39911L6.60011 2.40783C6.23447 2.0422 5.64008 2.0422 5.27445 2.40783L2.42565 5.25663C2.24814 5.43476 2.15063 5.6704 2.15063 5.92101C2.15063 6.17101 2.24814 6.40603 2.42439 6.58164C2.72065 6.87728 3.10503 7.27166 3.39754 7.57354C3.57379 7.75542 3.80943 7.85667 4.06192 7.85854C4.06505 7.85854 4.06754 7.85854 4.07003 7.85854C4.32067 7.85854 4.55567 7.76104 4.73318 7.58291L7.59136 4.72474C7.95702 4.35913 7.95702 3.76474 7.59139 3.39911ZM7.15014 4.28349L4.29196 7.14166C4.23196 7.20166 4.14257 7.23105 4.06822 7.23354C3.98445 7.23292 3.90635 7.19979 3.84758 7.13917C3.55258 6.8348 3.16568 6.43791 2.86693 6.13978C2.80819 6.08103 2.77567 6.00351 2.77567 5.92101C2.77567 5.83725 2.80816 5.7585 2.86754 5.69914L5.71635 2.85034C5.77761 2.78908 5.85759 2.75908 5.9376 2.75908C6.01761 2.75908 6.09759 2.78908 6.15886 2.85034L7.15014 3.84098C7.20888 3.90036 7.2414 3.97847 7.2414 4.06223C7.24137 4.14599 7.20888 4.22413 7.15014 4.28349Z"></path>
                                    <path d="M8.97151 6.65419L7.09646 4.77915C6.97459 4.65727 6.77645 4.65727 6.65457 4.77915C6.53269 4.90103 6.53269 5.09917 6.65457 5.22104L8.30836 6.87483L6.87521 8.30797L5.2208 6.65419C5.09893 6.53231 4.90079 6.53231 4.77891 6.65419C4.65703 6.77606 4.65703 6.9742 4.77891 7.09608L6.65395 8.97111C6.71521 9.03173 6.7952 9.06238 6.87521 9.06238C6.95522 9.06238 7.0352 9.03176 7.09646 8.97111L8.97151 7.09608C9.09339 6.97417 9.09339 6.77606 8.97151 6.65419Z"></path>
                                    <path d="M6.15835 3.84153C6.03647 3.71965 5.83833 3.71965 5.71645 3.84153L3.84141 5.71657C3.71953 5.83845 3.71953 6.03659 3.84141 6.15847C3.90267 6.21909 3.98265 6.24973 4.06266 6.24973C4.14268 6.24973 4.22266 6.21911 4.2833 6.15847L6.15835 4.28343C6.28023 4.16152 6.28023 3.96341 6.15835 3.84153Z"></path>
                                    <path d="M14.9086 11.9668L13.0336 10.0917C12.9117 9.96984 12.7136 9.96984 12.5917 10.0917L10.0917 12.5918C9.96977 12.7136 9.96977 12.9118 10.0917 13.0337L11.9667 14.9087C12.0279 14.9693 12.1079 15 12.1879 15C12.268 15 12.3479 14.9693 12.4086 14.9081C12.5305 14.7862 12.5305 14.5881 12.4086 14.4662L10.7548 12.8124L12.813 10.7542L14.4668 12.4086C14.5886 12.5305 14.7868 12.5305 14.9086 12.4086C15.0305 12.2868 15.0305 12.0886 14.9086 11.9668Z"></path>
                                    <path d="M13.1025 10.1961C13.0844 10.1498 13.0562 10.1098 13.0206 10.0786C12.9137 9.94041 12.4125 9.16728 11.3025 7.376C11.1518 7.13286 10.9025 6.97412 10.6187 6.94099C10.3318 6.90785 10.0505 7.00661 9.84555 7.21161L7.20488 9.85229C7.00299 10.0548 6.90487 10.3329 6.93613 10.6173C6.96739 10.9017 7.12364 11.153 7.3649 11.3067L10.145 13.0761C10.1969 13.1093 10.255 13.1249 10.3131 13.1249C10.3937 13.1249 10.4738 13.0936 10.5331 13.0324L13.0332 10.5323C13.1213 10.4442 13.1488 10.3123 13.1025 10.1961ZM10.2699 12.4142L7.70112 10.7798C7.62049 10.7286 7.56861 10.6448 7.558 10.5498C7.54739 10.4548 7.5805 10.3617 7.64739 10.2948L10.2881 7.65412C10.3487 7.59412 10.4281 7.56098 10.5112 7.56098C10.5231 7.56098 10.535 7.5616 10.5487 7.56286C10.6031 7.5691 10.7049 7.59599 10.7731 7.70598C11.6987 9.20039 12.1506 9.9279 12.4012 10.2829L10.2699 12.4142Z"></path>
                                    <path d="M11.1586 8.84171C11.0367 8.71984 10.8386 8.71984 10.7167 8.84171L8.84165 10.7168C8.71977 10.8386 8.71977 11.0368 8.84165 11.1587C8.90291 11.2193 8.9829 11.2499 9.06291 11.2499C9.14292 11.2499 9.2229 11.2193 9.28355 11.1587L11.1586 9.28361C11.2805 9.16173 11.2805 8.96359 11.1586 8.84171Z"></path>
                                    <path d="M9.063 3.12463C8.8905 3.12463 8.75049 3.26465 8.75049 3.43715V4.06215C8.75049 4.23466 8.8905 4.37467 9.063 4.37467C9.23551 4.37467 9.37552 4.23466 9.37552 4.06215V3.43715C9.37549 3.26465 9.23551 3.12463 9.063 3.12463Z"></path>
                                    <path d="M11.563 5.62476H10.938C10.7655 5.62476 10.6255 5.76477 10.6255 5.93727C10.6255 6.10978 10.7655 6.24979 10.938 6.24979H11.563C11.7355 6.24979 11.8755 6.10978 11.8755 5.93727C11.8755 5.76477 11.7355 5.62476 11.563 5.62476Z"></path>
                                    <path d="M11.1586 3.84153C11.0367 3.71965 10.8385 3.71965 10.7167 3.84153L10.0917 4.46654C9.96977 4.58841 9.96977 4.78655 10.0917 4.90843C10.1529 4.96905 10.2329 4.99969 10.3129 4.99969C10.3929 4.99969 10.4729 4.96908 10.5335 4.90843L11.1586 4.28343C11.2804 4.16152 11.2804 3.96341 11.1586 3.84153Z"></path>
                                    <path d="M5.93776 10.6248C5.76526 10.6248 5.62524 10.7648 5.62524 10.9373V11.5623C5.62524 11.7348 5.76526 11.8749 5.93776 11.8749C6.11026 11.8749 6.25028 11.7348 6.25028 11.5623V10.9373C6.25028 10.7648 6.11026 10.6248 5.93776 10.6248Z"></path>
                                    <path d="M4.06276 8.74976H3.43776C3.26526 8.74976 3.12524 8.88977 3.12524 9.06227C3.12524 9.23478 3.26526 9.37479 3.43776 9.37479H4.06276C4.23527 9.37479 4.37528 9.23478 4.37528 9.06227C4.37528 8.88977 4.23527 8.74976 4.06276 8.74976Z"></path>
                                    <path d="M4.90831 10.0917C4.78643 9.96984 4.58829 9.96984 4.46642 10.0917L3.84141 10.7167C3.71953 10.8386 3.71953 11.0367 3.84141 11.1586C3.90267 11.2192 3.98265 11.2499 4.06266 11.2499C4.14268 11.2499 4.22266 11.2193 4.28331 11.1586L4.90831 10.5336C5.03019 10.4117 5.03019 10.2136 4.90831 10.0917Z"></path>
                                </g>
                                <defs>
                                    <clipPath id="clip0_195_32">
                                        <rect width="15" height="15"></rect>
                                    </clipPath>
                                </defs>
                            </svg>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
{/if}

    <!-- <div class="hudevo__speedometr"  in:fly={{ x: 50, duration: 500 }} out:fly={{ x: 50, duration: 250 }}>
        <div class="hudevo__speedometr_bottom">
            <div class="box-flex">
                <span class="hudevoicon-fuel"></span>
                {FuelProcent}
            </div>
        </div>
        <div class="box-column">
            <div class="box-between">
                <div class="hudevo__speedometr_title" style="color: {engine ? getSpeedColor (speed, maxSpeed) : 'rgba(255, 255, 255, 0.3)'};">{speed}</div>
                <div class="box-column">
                    <div class="box-flex">
                        <div class="hudevoicon-left" class:active={leftIL}></div>
                        <div class="hudevoicon-right" class:active={rightIL}></div>
                    </div>
                    <div class="hudevo__speedometr_gray">{translateText('player2', 'км/ч')}</div>
                </div>
                <div class="box-column">
                    <div class="hudevoicon-engine hudevo__speedometr_icon" class:active={engine}></div>
                    <div class="hudevo__speedometr_text">{keysName[$keys[38]]}</div>
                </div>
                <div class="box-column">
                    <div class="hud__icon-cruisecontrol hudevo__speedometr_icon"></div>
                    <div class="hudevo__speedometr_text">{keysName[$keys[28]]}</div>
                </div>
                <div class="box-column">
                    <div class="hudevoicon-key hudevo__speedometr_icon" class:active={!doors}></div>
                    <div class="hudevo__speedometr_text">{keysName[$keys[39]]}</div>
                </div>
                <div class="box-column">
                    <div class="hudevoicon-bel hudevo__speedometr_icon" class:active={belt}></div>
                    <div class="hudevo__speedometr_text">G</div>
                </div>
            </div>
            <div class="hudevo__speedometr_fuel">
                <div class="filled" style="width: {FuelProcent}%"></div>
            </div>
        </div>
    </div> -->